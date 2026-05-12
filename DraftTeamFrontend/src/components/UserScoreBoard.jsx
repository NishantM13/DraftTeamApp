import { useReactTable, getCoreRowModel, flexRender } from "@tanstack/react-table";

function UserScoreboard({ players }) {
  const columns = [
    { accessorKey: "userName", header: "User" },
    ...(players.length > 0
      ? Object.keys(players[0].weeklyScores).map((weekNum) => ({
          accessorFn: (row) => row.weeklyScores[weekNum],
          header: `Week ${weekNum}`,
        }))
      : []),
    {
      id: "total",
      header: "Total",
      accessorFn: (row) =>
        Object.values(row.weeklyScores).reduce((sum, val) => sum + val, 0),
    },
  ];

  const table = useReactTable({
    data: players,
    columns,
    getCoreRowModel: getCoreRowModel(),
  });

  return (
    <table style={{ borderCollapse: "collapse", width: "100%" }}>
      <thead>
        {table.getHeaderGroups().map((headerGroup) => (
          <tr key={headerGroup.id}>
            {headerGroup.headers.map((header) => (
              <th
                key={header.id}
                style={{ border: "1px solid #ccc", padding: "8px" }}
              >
                {flexRender(header.column.columnDef.header, header.getContext())}
              </th>
            ))}
          </tr>
        ))}
      </thead>
      <tbody>
        {table.getRowModel().rows.map((row) => (
          <tr key={row.id}>
            {row.getVisibleCells().map((cell) => (
              <td
                key={cell.id}
                style={{ border: "1px solid #ccc", padding: "8px" }}
              >
                {flexRender(cell.column.columnDef.cell, cell.getContext())}
              </td>
            ))}
          </tr>
        ))}
      </tbody>
    </table>
  );
}

export default UserScoreboard;
