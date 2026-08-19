---
name: react-tanstack
description: Reference for Vite + React 18 + TypeScript + TanStack Query/Router + shadcn/ui + Tailwind + Biome. Use when scaffolding, reviewing, or refactoring React code in this stack. Triggers on "Vite", "React component", "React hook", "TanStack Query", "TanStack Router", "useQuery", "useMutation", "useSearch", "shadcn", "Radix", "Tailwind", "cn()", "React Hook Form", "Zod", "Biome", "Vitest", "Testing Library", "Playwright", "pnpm", "TypeScript strict", "noUncheckedIndexedAccess".
license: MIT
---

# React + Vite + TanStack Reference

Deep-dive reference for the frontend stack this user works in. Load this
when the user is writing, reviewing, or refactoring React code in this
style. The agent prompts already cover the surface; this skill fills in
the patterns.

## Project layout

```
src/
  main.tsx                       # Entry. ReactDOM.createRoot, StrictMode, RouterProvider.
  app.tsx                        # Root layout, providers, query client.
  routes/                        # File-based routes (TanStack Router).
    __root.tsx                   # Root outlet, devtools, layout.
    index.tsx                    # / page.
    orders.index.tsx             # /orders list.
    orders.$orderId.tsx          # /orders/:orderId detail.
    settings.tsx                 # /settings.
  features/                      # Or components/ for shared-only.
    orders/
      api/
        get-orders.ts            # Query hook factory.
        place-order.ts           # Mutation hook factory.
        query-keys.ts            # Centralised query keys.
      components/
        orders-table.tsx
        order-form.tsx
      lib/
        schemas.ts               # Zod schemas.
      routes/                    # Feature-local route files.
    settings/
      components/
      api/
  components/
    ui/                          # shadcn primitives. Don't add wrappers here.
      button.tsx
      input.tsx
      dialog.tsx
    layout/                      # Header, sidebar, footer.
    branded/                     # Project-specific composites.
  hooks/
    use-debounced-value.ts
    use-media-query.ts
  lib/
    utils.ts                     # cn(), formatters.
    api-client.ts                # fetch wrapper, base URL, error handling.
    auth.ts                      # Token storage, refresh.
  styles/
    globals.css                  # Tailwind base + tokens.
  test/
    setup.ts                     # Testing Library setup, MSW.
  types/
    api.ts                       # Generated from OpenAPI (orval / openapi-typescript).
tests/
  e2e/                           # Playwright.
    orders.spec.ts
```

## The five rules

1. **Server state is TanStack Query's job.** Anything that lives on a
   server goes through `useQuery` / `useMutation`. Don't put it in
   `useState` and don't refetch on every render.
2. **URL is the source of truth.** Filters, sort, page, tab, search —
   all live in `useSearch()` from TanStack Router. Components read from
   the URL, mutations write to the URL via `router.navigate`.
3. **No `any`.** Discriminated unions for variant props. `as` only with
   a comment explaining why.
4. **Accessibility by default.** Every interactive control has a label.
   Every dialog has focus management. Use shadcn primitives before
   rolling your own.
5. **Co-locate.** Styles, tests, and small helpers live next to the
   component they belong to. No `__tests__` directories unless the
   project already uses them.

## TanStack Query

### Query keys

Centralise. Don't construct keys inline.

```typescript
// features/orders/api/query-keys.ts
import { scope } from "@/lib/query-scope";

export const orderKeys = scope("orders", {
  all: null,
  list: (params: ListParams) => [{ ...params }],
  detail: (id: string) => [id],
});

// usage
queryKey: orderKeys.list({ page: 1, status: "open" })
```

### Query hook

```typescript
// features/orders/api/get-orders.ts
import { useQuery } from "@tanstack/react-query";
import { api } from "@/lib/api-client";
import { orderKeys } from "./query-keys";

export function useOrders(params: ListParams) {
  return useQuery({
    queryKey: orderKeys.list(params),
    queryFn: async () => {
      const res = await api.get("/api/orders", { params });
      return res.data;
    },
    placeholderData: keepPreviousData,
    staleTime: 30_000,
  });
}
```

### Mutation hook

```typescript
// features/orders/api/place-order.ts
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/api-client";
import { orderKeys } from "./query-keys";

export function usePlaceOrder() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (input: PlaceOrderInput) => api.post("/api/orders", input),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: orderKeys.all });
    },
  });
}
```

### Route loader

```typescript
// routes/orders.index.tsx
import { createFileRoute } from "@tanstack/react-router";
import { useOrders } from "@/features/orders/api/get-orders";

export const Route = createFileRoute("/orders/")({
  validateSearch: (search) => listParamsSchema.parse(search),
  loaderDeps: ({ search }) => search,
  component: OrdersPage,
});

function OrdersPage() {
  const search = Route.useSearch();
  const { data, isPending, isError } = useOrders(search);
  if (isPending) return <Loading />;
  if (isError) return <ErrorState />;
  return <OrdersTable orders={data.items} />;
}
```

## Forms

React Hook Form + Zod resolver. Don't roll your own validation.

```typescript
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { usePlaceOrder } from "@/features/orders/api/place-order";

const formSchema = z.object({
  customerId: z.string().uuid(),
  notes: z.string().max(500).optional(),
});

export function OrderForm() {
  const form = useForm({
    resolver: zodResolver(formSchema),
    defaultValues: { customerId: "", notes: "" },
  });
  const placeOrder = usePlaceOrder();

  const onSubmit = form.handleSubmit((values) => {
    placeOrder.mutate(values, {
      onSuccess: () => {
        form.reset();
        toast.success("Order placed.");
      },
    });
  });

  return (
    <form onSubmit={onSubmit}>
      <FormField
        control={form.control}
        name="customerId"
        render={({ field }) => (
          <FormItem>
            <FormLabel>Customer</FormLabel>
            <FormControl><Input {...field} /></FormControl>
            <FormMessage />
          </FormItem>
        )}
      />
      <Button type="submit" disabled={placeOrder.isPending}>
        {placeOrder.isPending ? "Placing order..." : "Place order"}
      </Button>
    </form>
  );
}
```

## shadcn/ui patterns

- **Don't wrap shadcn primitives in extra components** unless you have
  a real reason. Most projects should
  `import { Button } from "@/components/ui/button"`.
- When you do wrap, the wrapper lives in `src/components/`, not
  `src/components/ui/`.
- Use `cn(...)` for class merging. Don't write `${className1}
  ${className2}`.
- Use `asChild` from shadcn primitives when you need a `<Button>` that
  renders as a `<Link>` or `<a>`.

```typescript
<Button asChild>
  <Link to="/orders/$orderId" params={{ orderId: order.id }}>
    View order
  </Link>
</Button>
```

## TypeScript

```json
// tsconfig.json
{
  "compilerOptions": {
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "noImplicitOverride": true,
    "noFallthroughCasesInSwitch": true,
    "exactOptionalPropertyTypes": true,
    "moduleResolution": "bundler",
    "module": "ESNext",
    "target": "ES2022",
    "jsx": "react-jsx",
    "paths": {
      "@/*": ["./src/*"]
    }
  }
}
```

`noUncheckedIndexedAccess` makes `arr[0]` return `T | undefined`.
This catches a class of bugs. Don't disable it.

## Testing

### Component test

```typescript
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { OrdersTable } from "./orders-table";

it("renders an empty state when there are no orders", () => {
  render(<OrdersTable orders={[]} />);
  expect(screen.getByRole("status")).toHaveTextContent(/no orders/i);
});
```

### Playwright (E2E)

```typescript
import { test, expect } from "@playwright/test";

test("user can place an order", async ({ page }) => {
  await page.goto("/orders");
  await page.getByRole("link", { name: /new order/i }).click();
  await page.getByLabel(/customer/i).fill("...");
  await page.getByRole("button", { name: /place order/i }).click();
  await expect(page.getByText(/order placed/i)).toBeVisible();
});
```

- Use `getByRole` and `getByLabel`, not `getByText` or CSS selectors.
- Mock at the network layer (MSW for component tests, Playwright's
  `--web-server` for E2E). Don't mock child components.
- Run E2E in CI only. Vitest at every commit.

## Things that bite

- **Passing onClick to a non-button.** Use `<button>` and `<a>` for
  their respective primitives. Don't make a `<div>` clickable.
- **Inferring types from `useQuery`.** Don't rely on `QueryFunction`
  inference if the response shape is a union. Type the hook signature.
- **Forgetting to invalidate.** When a mutation changes the server
  state, `invalidateQueries` for the affected keys in `onSuccess`.
- **Loading state with `isLoading` only.** Always handle `isPending`,
  `isError`, and the empty state.
- **Stale `useEffect` for fetching.** Use a query hook, not `useEffect`.
- **One mega `useEffect`.** Multiple small, focused effects > one
  catch-all.
- **`dangerouslySetInnerHTML` without sanitisation.** Use DOMPurify or
  don't.
- **Inline styles for design tokens.** Use Tailwind utilities. Add a
  custom token via `theme.extend` in `tailwind.config.ts` if needed.

## References

- `Vite`: `https://vitejs.dev/`
- `React`: `https://react.dev/`
- `TanStack Query`: `https://tanstack.com/query/latest`
- `TanStack Router`: `https://tanstack.com/router/latest`
- `shadcn/ui`: `https://ui.shadcn.com/`
- `Tailwind`: `https://tailwindcss.com/`
- `Biome`: `https://biomejs.dev/`
- `React Hook Form`: `https://react-hook-form.com/`
- `Zod`: `https://zod.dev/`
- `Vitest`: `https://vitest.dev/`
- `Testing Library`: `https://testing-library.com/`
- `Playwright`: `https://playwright.dev/`
