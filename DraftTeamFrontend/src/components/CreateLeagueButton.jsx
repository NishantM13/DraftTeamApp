import { useState } from "react";
import FormOverlay from "./FormOverlay";
import CreateLeagueForm from "./CreateLeagueForm";

function CreateLeagueButton() {
  const [open, setOpen] = useState(false);

  return (
    <>
      <button onClick={() => setOpen(true)}>Create League</button>
      {open && (
        <FormOverlay onClose={() => setOpen(false)} header="Create League">
          <CreateLeagueForm onSuccess={() => setOpen(false)} />
        </FormOverlay>
      )}
    </>
  );
}

export default CreateLeagueButton;
