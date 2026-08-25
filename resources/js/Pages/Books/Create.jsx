import { useForm } from "@inertiajs/react";
import BookForm from "./BookForm";

export default function Create() {
  const { data, setData, post, errors, processing } = useForm({
    title: "",
    author: "",
    genre: "",
    publishedYear: "",
    isbn: "",
    quantity: 1,
  });

  function handleSubmit(e) {
    e.preventDefault();
    post("/books");
  }

  return (
    <div className="max-w-2xl mx-auto p-6">
      <h1 className="text-2xl font-bold text-gray-800 mb-6">Add Book</h1>
      <BookForm
        data={data}
        setData={setData}
        errors={errors}
        onSubmit={handleSubmit}
        submitLabel={processing ? "Saving..." : "Save Book"}
      />
    </div>
  );
}
