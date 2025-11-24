import Link from "next/link";

export default function Home() {
  return (
    <main className="min-h-screen p-8">
      <div className="max-w-7xl mx-auto">
        <h1 className="text-4xl font-bold mb-8">Workflow Orchestrator</h1>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <Link
            href="/workflows"
            className="p-6 border rounded-lg hover:bg-gray-100 dark:hover:bg-gray-800 transition"
          >
            <h2 className="text-2xl font-semibold mb-2">Workflows</h2>
            <p className="text-gray-600 dark:text-gray-400">
              Manage workflow definitions and instances
            </p>
          </Link>
          <Link
            href="/designer"
            className="p-6 border rounded-lg hover:bg-gray-100 dark:hover:bg-gray-800 transition"
          >
            <h2 className="text-2xl font-semibold mb-2">Workflow Designer</h2>
            <p className="text-gray-600 dark:text-gray-400">
              Create and edit workflows with drag-and-drop
            </p>
          </Link>
        </div>
      </div>
    </main>
  );
}

