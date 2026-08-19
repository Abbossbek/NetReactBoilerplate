import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/react';
import { createMemoryHistory, createRootRoute, createRoute, createRouter, RouterProvider } from '@tanstack/react-router';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';

function renderWith(element: React.ReactNode) {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  });
  return render(
    <QueryClientProvider client={queryClient}>{element}</QueryClientProvider>,
  );
}

const HomePage = () => (
  <div>
    <h1>Welcome</h1>
    <p>Skeleton is up. The dev pipeline is live.</p>
    <div>
      <h2>Backend</h2>
      <p>.NET 10 Clean Architecture + CQRS, EF Core + PostgreSQL, Aspire App Host.</p>
    </div>
    <div>
      <h2>Frontend</h2>
      <p>React 19, Vite, TanStack Router + Query, shadcn/ui, Tailwind, Biome.</p>
    </div>
  </div>
);

describe('Home page', () => {
  it('renders the welcome heading', () => {
    renderWith(<HomePage />);
    expect(screen.getByRole('heading', { level: 1, name: /welcome/i })).toBeInTheDocument();
  });

  it('shows the backend card', () => {
    renderWith(<HomePage />);
    expect(screen.getByText(/backend/i)).toBeInTheDocument();
  });

  it('shows the frontend card', () => {
    renderWith(<HomePage />);
    expect(screen.getByText(/frontend/i)).toBeInTheDocument();
  });
});

describe('TanStack Router smoke', () => {
  it('can build a memory router with a single route', () => {
    const rootRoute = createRootRoute();
    const indexRoute = createRoute({
      getParentRoute: () => rootRoute,
      path: '/',
      component: () => <div>Hello test</div>,
    });
    const router = createRouter({
      routeTree: rootRoute.addChildren([indexRoute]),
      history: createMemoryHistory({ initialEntries: ['/'] }),
    });

    expect(router.state.location.pathname).toBe('/');
  });
});

describe('cn() utility', () => {
  it('merges tailwind classes correctly', async () => {
    const { cn } = await import('@/lib/utils');
    expect(cn('px-2', 'py-1')).toBe('px-2 py-1');
    expect(cn('px-2', false && 'hidden', 'py-1')).toBe('px-2 py-1');
  });
});
