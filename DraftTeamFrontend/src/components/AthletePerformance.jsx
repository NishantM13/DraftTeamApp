import { useReactTable, getCoreRowModel, flexRender } from "@tanstack/react-table";

function AthletePerformance({ athletes }) {
  const columns = [
    { accessorKey: "athleteName", header: "Athlete" },
    ...(athletes.length > 0
      ? Object.keys(athletes[0].stats).map(statName => ({
          accessorFn: row => row.stats[statName],
          header: statName,
        }))
      : []),
  ];

  const table = useReactTable({
    data: athletes,
    columns,
    getCoreRowModel: getCoreRowModel(),
  });

  return (
    <table style={{ borderCollapse: "collapse", width: "100%" }}>
      <thead>
        {table.getHeaderGroups().map(headerGroup => (
          <tr key={headerGroup.id}>
            {headerGroup.headers.map(header => (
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
        {table.getRowModel().rows.map(row => (
          <tr key={row.id}>
            {row.getVisibleCells().map(cell => (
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

export default AthletePerformance;
