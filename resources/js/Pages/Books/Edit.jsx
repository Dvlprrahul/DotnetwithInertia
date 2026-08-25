import { useForm } from "@inertiajs/react";
import BookForm from "./BookForm";

export default function Edit({ book }) {
  const { data, setData, put, errors, processing } = useForm({
    title: book.title,
    author: book.author,
    genre: book.genre || "",
    publishedYear: book.publishedYear || "",
    isbn: book.isbn || "",
    quantity: book.quantity,
  });

  function handleSubmit(e) {
    e.preventDefault();
    put(`/books/${book.id}`);
  }

  return (
    <div className="max-w-2xl mx-auto p-6">
      <h1 className="text-2xl font-bold text-gray-800 mb-6">Edit Book</h1>
      <BookForm
        data={data}
        setData={setData}
        errors={errors}
        onSubmit={handleSubmit}
        submitLabel={processing ? "Updating..." : "Update Book"}
      />
    </div>
  );
}
