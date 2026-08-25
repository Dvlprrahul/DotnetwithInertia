import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  base: "/build/",
  build: {
    manifest: true,
    outDir: "wwwroot/build",
    emptyOutDir: true,
    rollupOptions: {
      input: "resources/js/app.jsx",
    },
  },
  server: {
    port: 5173,
    strictPort: true,
    cors: true,
    origin: "http://localhost:5173",
  },
});
