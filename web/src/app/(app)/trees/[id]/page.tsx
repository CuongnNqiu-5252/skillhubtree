import TreeEditor from "@/features/trees/components/TreeEditor";

export default async function TreeDetailPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;
  return <TreeEditor treeId={id} />;
}
