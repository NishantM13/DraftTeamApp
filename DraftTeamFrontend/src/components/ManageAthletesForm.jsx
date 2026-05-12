import { useState } from "react";
import api from "../services/api";

function ManageAthletesForm({ leagueId, onSuccess }) {
  const [fields, setFields] = useState([{ name: "", description: "" }]);

  const handleAdd = () => setFields([...fields, { name: "", description: "" }]);
  const handleRemove = () =>
    fields.length > 1 && setFields(fields.slice(0, -1));

  const handleChange = (index, key, value) => {
    const updated = [...fields];
    updated[index][key] = value;
    setFields(updated);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = { athletes: fields };

    try {
      await api.post(`/Athlete/${leagueId}/create`, payload);
      if (onSuccess) onSuccess();
      setFields([{ name: "", description: "" }]);
    } catch (err) {
      console.error("Error creating athletes:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      {fields.map((field, index) => (
        <div key={index} style={{ marginBottom: "12px" }}>
          <input
            type="text"
            placeholder="Name"
            value={field.name}
            onChange={(e) => handleChange(index, "name", e.target.value)}
            style={{ width: "100%", marginBottom: "6px" }}
            required
          />
          <textarea
            placeholder="Description"
            value={field.description}
            onChange={(e) =>
              handleChange(index, "description", e.target.value)
            }
            style={{ width: "100%" }}
            required
          />
        </div>
      ))}

      <div style={{ display: "flex", gap: "8px", marginBottom: "12px" }}>
        <button type="button" onClick={handleAdd}>
          Add Athlete
        </button>
        <button type="button" onClick={handleRemove}>
          Remove Athlete
        </button>
      </div>

      <button type="submit">Submit</button>
    </form>
  );
}

export default ManageAthletesForm;
