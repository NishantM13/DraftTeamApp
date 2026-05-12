import { useState } from "react";
import api from "../services/api";

function ManageStatsForm({ leagueId, onSuccess }) {
  const [fields, setFields] = useState([
    { description: "", multiplier: 0, isBinary: false },
  ]);

  const handleAdd = () =>
    setFields([...fields, { description: "", multiplier: 0, isBinary: false }]);
  const handleRemove = () =>
    fields.length > 1 && setFields(fields.slice(0, -1));

  const handleChange = (index, key, value) => {
    const updated = [...fields];
    updated[index][key] = value;
    setFields(updated);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = { stats: fields };

    try {
      await api.post(`/Stats/${leagueId}/create`, payload);
      if (onSuccess) onSuccess();
      setFields([{ description: "", multiplier: 0, isBinary: false }]);
    } catch (err) {
      console.error("Error creating stats:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      {fields.map((field, index) => (
        <div key={index} style={{ marginBottom: "12px" }}>
          <textarea
            placeholder="Description"
            value={field.description}
            onChange={(e) =>
              handleChange(index, "description", e.target.value)
            }
            style={{ width: "100%", marginBottom: "6px" }}
            required
          />
          <input
            type="number"
            placeholder="Multiplier"
            value={field.multiplier}
            onChange={(e) =>
              handleChange(index, "multiplier", e.target.value)
            }
            style={{ width: "100%", marginBottom: "6px" }}
            required
          />
          <label style={{ display: "flex", alignItems: "center", gap: "6px" }}>
            <input
              type="checkbox"
              checked={field.isBinary}
              onChange={(e) =>
                handleChange(index, "isBinary", e.target.checked)
              }
            />
            Yes/No
          </label>
        </div>
      ))}

      <div style={{ display: "flex", gap: "8px", marginBottom: "12px" }}>
        <button type="button" onClick={handleAdd}>
          Add Stat
        </button>
        <button type="button" onClick={handleRemove}>
          Remove Stat
        </button>
      </div>

      <button type="submit">Submit</button>
    </form>
  );
}

export default ManageStatsForm;
