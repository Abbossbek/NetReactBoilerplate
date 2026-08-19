import { createFileRoute } from '@tanstack/react-router';

export const Route = createFileRoute('/')({
  component: HomePage,
});

function HomePage() {
  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl font-bold tracking-tight">Welcome</h1>
        <p className="text-muted-foreground mt-2">
          Skeleton is up. The dev pipeline is live.
        </p>
      </div>
      <div className="grid gap-4 md:grid-cols-2">
        <div className="rounded-lg border bg-card p-6 text-card-foreground">
          <h2 className="font-semibold">Backend</h2>
          <p className="text-muted-foreground mt-2 text-sm">
            .NET 10 Clean Architecture + CQRS, EF Core + PostgreSQL, Aspire App Host.
          </p>
        </div>
        <div className="rounded-lg border bg-card p-6 text-card-foreground">
          <h2 className="font-semibold">Frontend</h2>
          <p className="text-muted-foreground mt-2 text-sm">
            React 19, Vite, TanStack Router + Query, shadcn/ui, Tailwind, Biome.
          </p>
        </div>
      </div>
    </div>
  );
}
