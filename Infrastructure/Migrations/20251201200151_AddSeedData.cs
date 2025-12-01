using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "base_questions",
                columns: new[] { "id_base_question", "created_at", "cut_number", "deleted_at", "order", "question_type", "statement", "updated_at" },
                values: new object[,]
                {
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2895"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7679), 1, null, 1, 0, "¿Cómo percibe el inicio de la clase en este módulo?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2896"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7683), 1, null, 2, 0, "¿El profesor explicó claramente la estructura y dinámica de la asignatura?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2897"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7685), 1, null, 3, 0, "En las primeras sesiones, ¿los temas se comprendieron con facilidad?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2898"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7686), 1, null, 4, 0, "¿El ambiente en clase se ha sentido respetuoso y agradable?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2899"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7688), 1, null, 5, 0, "¿El profesor ha estado disponible y atento para resolver tus dudas?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2900"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7690), 1, null, 6, 0, "¿Se sientes motivado(a) a continuar participando activamente en esta clase?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2901"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7691), 1, null, 7, 1, "Menciona algo que el profesor hizo bien al inicio y que debería mantener:", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2902"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7692), 2, null, 1, 0, "A medida que avanza el módulo, ¿las explicaciones del profesor siguen siendo claras?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2903"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7697), 2, null, 2, 0, "¿Las actividades o ejemplos utilizados han ayudado a comprender mejor los temas?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2904"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7700), 2, null, 3, 0, "¿La retroalimentación que recibe del profesor ha servido para mejorar su desempeño?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2905"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7701), 2, null, 4, 0, "¿El ritmo de la clase ha sido adecuado (ni demasiado rápido ni demasiado lento)?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2906"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7705), 2, null, 5, 0, "Cuando surgen dificultades, ¿el profesor brinda acompañamiento oportuno?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2907"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7706), 2, null, 6, 0, "¿Siente que está avanzando en su aprendizaje dentro de la asignatura?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2908"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7707), 2, null, 7, 1, "Una acción o cambio que podría mejorar aún más la clase sería:", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2909"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7708), 3, null, 1, 0, "¿Considera que aprende contenidos y habilidades relevantes en esta asignatura?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2910"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7709), 3, null, 2, 0, "¿El profesor logró integrar los temas para dar coherencia al cierre del módulo?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2911"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7765), 3, null, 3, 0, "¿La forma de evaluación fue coherente con los temas trabajados (sin sorpresas)?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2912"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7766), 3, null, 4, 0, "¿Lo aprendido te resulta útil para su vida académica, profesional o personal?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2913"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7768), 3, null, 5, 0, "¿El trato del profesor fue respetuoso y positivo durante todo el módulo?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2914"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7769), 3, null, 6, 0, "En general, ¿cómo califica su experiencia con este profesor durante el módulo?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2915"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7770), 3, null, 7, 0, "¿Le gustaría volver a tener clases con este profesor en el futuro?", null },
                    { new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2916"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7772), 3, null, 8, 1, "Menciona algo que el profesor hizo muy bien y que debería mantener en sus clases:", null }
                });

            migrationBuilder.InsertData(
                table: "program_types",
                columns: new[] { "id_program_type", "code", "created_at", "deleted_at", "updated_at" },
                values: new object[,]
                {
                    { new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), "TÉCNICOS LABORALES", new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, null },
                    { new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), "PREGRADOS", new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, null },
                    { new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), "POSTGRADOS", new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, null }
                });

            migrationBuilder.InsertData(
                table: "shifts",
                columns: new[] { "id_shift", "created_at", "deleted_at", "name", "updated_at" },
                values: new object[,]
                {
                    { new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Diurna", null },
                    { new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Nocturna", null },
                    { new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Fines de semana", null }
                });

            migrationBuilder.InsertData(
                table: "professors",
                columns: new[] { "id_professor", "created_at", "deleted_at", "document", "full_name", "id_shift", "updated_at" },
                values: new object[,]
                {
                    { new Guid("33410030-6e36-46a6-9799-4d89df40602c"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7332), null, "98396467", "Rubén Amador", new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), null },
                    { new Guid("5d3a7bbb-1063-4caf-ae30-0430155427e2"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7315), null, "57117410", "Claudia Delagarza", new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), null }
                });

            migrationBuilder.InsertData(
                table: "programs",
                columns: new[] { "id_program", "created_at", "deleted_at", "name", "id_program_type", "total_periods", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Animación 2D y 3D", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("11c44f30-95cf-4a6c-b379-9742ed24234b"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Auxiliar en Talento Humano", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("16a9a30e-25a3-4fd1-b8b1-395bd0635a6a"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Cocina Nacional e Internacional", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("201206be-aa79-486c-be20-321394c78ac3"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Auxiliar de Diseño Gráfico", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("274bdde4-ee5c-4218-ba05-800b69a3c06b"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Administración de Empresas", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("34808bde-a695-4d82-b9a3-c27afb4e5102"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Derecho Penal y Criminalística", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), 4, null },
                    { new Guid("34d5350d-9c07-421f-90e3-082ae5f385fe"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Inglés y Francés", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("395a0e9d-2849-4e8f-b970-9904efe02b00"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Operaciones de Software y Redes de Cómputo", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("401fedc7-6d8c-43c4-83eb-0c6e195cb0c0"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Contaduría Pública", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("4ec56734-2694-4667-9fbe-59d054ced411"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Psicología", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("53e94384-bb5d-449f-9134-cc4eceb875bb"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Auxiliar en Clínica Veterinaria", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("7b133a3d-5d31-4aea-89f8-7af1215abbcb"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Ingeniería Industrial", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("80a7075d-012a-4542-b4b5-d52edd62894e"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Gerencia de Empresas", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), 4, null },
                    { new Guid("8ba37073-cf24-4470-80a5-d052fc0cfabd"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Ingeniería de Software", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("8d4a55c9-b952-41f6-8fd6-8462eedb7ccf"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Ingeniería de Sistemas", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("9572286b-d7bc-4089-b847-6c77592b1532"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Derecho", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("95c5920a-9af2-4037-9c39-d8a8e0137ac8"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Productos Interactivos Digitales (Videojuegos)", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("a3da3ef7-6ac2-4ff5-bfb8-7202988e4165"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Diseño, Confección y Mercadeo de Moda", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("b0f5d4ab-2089-44be-8927-d048d7211bda"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Auxiliar Administrativo", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("b125b54d-1e46-4ce4-948b-3af43edbf758"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Derecho Administrativo y Contractual", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), 4, null },
                    { new Guid("bb89a0ce-5b5e-4c39-be05-afb32c1401f2"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Gerencia en Talento Humano", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), 4, null },
                    { new Guid("c4c7d834-6476-4980-b1e3-e19af10b7609"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Medicina Veterinaria y Zootecnia", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("cac98423-ee46-4d2a-a3c1-98e837ddd414"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Gerencia Financiera", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"), 4, null },
                    { new Guid("cc9b0bfe-4c41-456d-99a6-8f5d8801a4f8"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Auxiliar Contable y Financiero", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("d5696883-d882-40a9-9f37-2ea7846edac9"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Auxiliar en Enfermería", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("da47a4c8-e08e-45f1-9a24-35ac93f096f8"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Arquitectura", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), 10, null },
                    { new Guid("dfa4974a-dfe8-4582-8570-033266d0edce"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Seguridad Ocupacional", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null },
                    { new Guid("eb759e64-d134-43eb-b0a8-496a7e806a1e"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, "Investigadores Criminalísticos y Judiciales", new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), 2, null }
                });

            migrationBuilder.InsertData(
                table: "students",
                columns: new[] { "id_student", "created_at", "deleted_at", "document", "full_name", "phone_number", "id_shift", "updated_at" },
                values: new object[,]
                {
                    { new Guid("01714f78-b877-4bea-937c-3a9d46f42744"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7511), null, "868719117", "Rocío Correa", "951104556", new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"), null },
                    { new Guid("ba724fa7-f516-4075-b38a-8bcb75e82999"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7549), null, "453226227", "Alejandro Nevárez", "906-414-579", new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"), null }
                });

            migrationBuilder.InsertData(
                table: "periods",
                columns: new[] { "id_period", "created_at", "deleted_at", "period_number", "id_program", "updated_at" },
                values: new object[,]
                {
                    { new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, 1, new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), null },
                    { new Guid("d09cd895-5902-4c9d-a56a-163902892a28"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, 2, new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), null }
                });

            migrationBuilder.InsertData(
                table: "modules",
                columns: new[] { "id_module", "created_at", "deleted_at", "module_number", "id_period", "updated_at" },
                values: new object[,]
                {
                    { new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, 1, new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), null },
                    { new Guid("b06c34bd-1fd5-4b7f-b5d4-0ed6f79f0975"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, 2, new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), null }
                });

            migrationBuilder.InsertData(
                table: "subjects",
                columns: new[] { "id_subject", "created_at", "deleted_at", "id_module", "name", "subject_number", "updated_at" },
                values: new object[,]
                {
                    { new Guid("1f2faea8-5c7c-4c3b-a413-5f65648093b5"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), "Español", 2, null },
                    { new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), "Matemáticas", 1, null }
                });

            migrationBuilder.InsertData(
                table: "cuts",
                columns: new[] { "id_cut", "ActivatedAt", "ActiveFrom", "ActiveUntil", "created_at", "cut_number", "deleted_at", "duration_in_days", "FinalizedAt", "Status", "id_subject", "updated_at" },
                values: new object[,]
                {
                    { new Guid("7fe48dcd-f5f3-4139-867e-c22d4e3c5e47"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), 1, null, 7, null, "ACTIVE", new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e"), null },
                    { new Guid("9488139b-fc7f-4d7c-8071-8c463c1dcfed"), null, null, null, new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), 2, null, 7, null, "PENDING", new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e"), null },
                    { new Guid("ee9fbfbb-ffea-4fe0-9b12-6853803940fd"), null, null, null, new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), 3, null, 7, null, "PENDING", new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e"), null }
                });

            migrationBuilder.InsertData(
                table: "professors_subjects",
                columns: new[] { "id_professor_subject", "created_at", "DeletedAt", "id_professor", "id_subject" },
                values: new object[,]
                {
                    { new Guid("5087d54f-2574-4a75-b264-4cf32b2d4e08"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7365), null, new Guid("5d3a7bbb-1063-4caf-ae30-0430155427e2"), new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e") },
                    { new Guid("af0679f3-7bc2-47e6-aa55-57524fd4c8ec"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(7397), null, new Guid("33410030-6e36-46a6-9799-4d89df40602c"), new Guid("1f2faea8-5c7c-4c3b-a413-5f65648093b5") }
                });

            migrationBuilder.InsertData(
                table: "student_enrollments",
                columns: new[] { "id_enrollment", "DeletedAt", "enrolled_at", "IsDeleted", "id_module", "id_period", "id_program", "id_student", "id_subject" },
                values: new object[,]
                {
                    { new Guid("6a02eadb-4429-4187-b874-8f2e72e81587"), null, new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), false, new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), new Guid("01714f78-b877-4bea-937c-3a9d46f42744"), new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e") },
                    { new Guid("8c99d2f5-2973-4a6a-85ce-d4a5fb7b7d14"), null, new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), false, new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), new Guid("ba724fa7-f516-4075-b38a-8bcb75e82999"), new Guid("1f2faea8-5c7c-4c3b-a413-5f65648093b5") }
                });

            migrationBuilder.InsertData(
                table: "evaluation_sessions",
                columns: new[] { "id_evaluation_session", "id_cut", "DeletedAt", "id_module", "id_period", "id_professor", "id_professor_subject", "id_program", "registered_at", "schedule_expires_at", "scheduled_date_time", "status", "id_student_enrollment", "id_student", "id_subject", "summary" },
                values: new object[,]
                {
                    { new Guid("e0324c03-3e3b-4697-8149-3a986cc96e2f"), new Guid("7fe48dcd-f5f3-4139-867e-c22d4e3c5e47"), null, new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), new Guid("33410030-6e36-46a6-9799-4d89df40602c"), new Guid("af0679f3-7bc2-47e6-aa55-57524fd4c8ec"), new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, null, "SCHEDULED", new Guid("8c99d2f5-2973-4a6a-85ce-d4a5fb7b7d14"), new Guid("ba724fa7-f516-4075-b38a-8bcb75e82999"), new Guid("1f2faea8-5c7c-4c3b-a413-5f65648093b5"), null },
                    { new Guid("f7197e2c-5c00-4fb8-bafa-6e9fa39ef397"), new Guid("7fe48dcd-f5f3-4139-867e-c22d4e3c5e47"), null, new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"), new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"), new Guid("5d3a7bbb-1063-4caf-ae30-0430155427e2"), new Guid("5087d54f-2574-4a75-b264-4cf32b2d4e08"), new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"), new DateTime(2025, 12, 1, 20, 1, 51, 468, DateTimeKind.Utc).AddTicks(6629), null, null, "SCHEDULED", new Guid("6a02eadb-4429-4187-b874-8f2e72e81587"), new Guid("01714f78-b877-4bea-937c-3a9d46f42744"), new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e"), null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2895"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2896"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2897"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2898"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2899"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2900"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2901"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2902"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2903"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2904"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2905"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2906"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2907"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2908"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2909"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2910"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2911"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2912"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2913"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2914"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2915"));

            migrationBuilder.DeleteData(
                table: "base_questions",
                keyColumn: "id_base_question",
                keyValue: new Guid("35fa6a23-bfa0-4923-bd58-d328cccb2916"));

            migrationBuilder.DeleteData(
                table: "cuts",
                keyColumn: "id_cut",
                keyValue: new Guid("9488139b-fc7f-4d7c-8071-8c463c1dcfed"));

            migrationBuilder.DeleteData(
                table: "cuts",
                keyColumn: "id_cut",
                keyValue: new Guid("ee9fbfbb-ffea-4fe0-9b12-6853803940fd"));

            migrationBuilder.DeleteData(
                table: "evaluation_sessions",
                keyColumn: "id_evaluation_session",
                keyValue: new Guid("e0324c03-3e3b-4697-8149-3a986cc96e2f"));

            migrationBuilder.DeleteData(
                table: "evaluation_sessions",
                keyColumn: "id_evaluation_session",
                keyValue: new Guid("f7197e2c-5c00-4fb8-bafa-6e9fa39ef397"));

            migrationBuilder.DeleteData(
                table: "modules",
                keyColumn: "id_module",
                keyValue: new Guid("b06c34bd-1fd5-4b7f-b5d4-0ed6f79f0975"));

            migrationBuilder.DeleteData(
                table: "periods",
                keyColumn: "id_period",
                keyValue: new Guid("d09cd895-5902-4c9d-a56a-163902892a28"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("11c44f30-95cf-4a6c-b379-9742ed24234b"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("16a9a30e-25a3-4fd1-b8b1-395bd0635a6a"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("201206be-aa79-486c-be20-321394c78ac3"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("274bdde4-ee5c-4218-ba05-800b69a3c06b"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("34808bde-a695-4d82-b9a3-c27afb4e5102"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("34d5350d-9c07-421f-90e3-082ae5f385fe"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("395a0e9d-2849-4e8f-b970-9904efe02b00"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("401fedc7-6d8c-43c4-83eb-0c6e195cb0c0"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("4ec56734-2694-4667-9fbe-59d054ced411"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("53e94384-bb5d-449f-9134-cc4eceb875bb"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("7b133a3d-5d31-4aea-89f8-7af1215abbcb"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("80a7075d-012a-4542-b4b5-d52edd62894e"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("8ba37073-cf24-4470-80a5-d052fc0cfabd"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("8d4a55c9-b952-41f6-8fd6-8462eedb7ccf"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("9572286b-d7bc-4089-b847-6c77592b1532"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("95c5920a-9af2-4037-9c39-d8a8e0137ac8"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("a3da3ef7-6ac2-4ff5-bfb8-7202988e4165"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("b0f5d4ab-2089-44be-8927-d048d7211bda"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("b125b54d-1e46-4ce4-948b-3af43edbf758"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("bb89a0ce-5b5e-4c39-be05-afb32c1401f2"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("c4c7d834-6476-4980-b1e3-e19af10b7609"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("cac98423-ee46-4d2a-a3c1-98e837ddd414"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("cc9b0bfe-4c41-456d-99a6-8f5d8801a4f8"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("d5696883-d882-40a9-9f37-2ea7846edac9"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("da47a4c8-e08e-45f1-9a24-35ac93f096f8"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("dfa4974a-dfe8-4582-8570-033266d0edce"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("eb759e64-d134-43eb-b0a8-496a7e806a1e"));

            migrationBuilder.DeleteData(
                table: "shifts",
                keyColumn: "id_shift",
                keyValue: new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"));

            migrationBuilder.DeleteData(
                table: "cuts",
                keyColumn: "id_cut",
                keyValue: new Guid("7fe48dcd-f5f3-4139-867e-c22d4e3c5e47"));

            migrationBuilder.DeleteData(
                table: "professors_subjects",
                keyColumn: "id_professor_subject",
                keyValue: new Guid("5087d54f-2574-4a75-b264-4cf32b2d4e08"));

            migrationBuilder.DeleteData(
                table: "professors_subjects",
                keyColumn: "id_professor_subject",
                keyValue: new Guid("af0679f3-7bc2-47e6-aa55-57524fd4c8ec"));

            migrationBuilder.DeleteData(
                table: "program_types",
                keyColumn: "id_program_type",
                keyValue: new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"));

            migrationBuilder.DeleteData(
                table: "program_types",
                keyColumn: "id_program_type",
                keyValue: new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e40"));

            migrationBuilder.DeleteData(
                table: "student_enrollments",
                keyColumn: "id_enrollment",
                keyValue: new Guid("6a02eadb-4429-4187-b874-8f2e72e81587"));

            migrationBuilder.DeleteData(
                table: "student_enrollments",
                keyColumn: "id_enrollment",
                keyValue: new Guid("8c99d2f5-2973-4a6a-85ce-d4a5fb7b7d14"));

            migrationBuilder.DeleteData(
                table: "professors",
                keyColumn: "id_professor",
                keyValue: new Guid("33410030-6e36-46a6-9799-4d89df40602c"));

            migrationBuilder.DeleteData(
                table: "professors",
                keyColumn: "id_professor",
                keyValue: new Guid("5d3a7bbb-1063-4caf-ae30-0430155427e2"));

            migrationBuilder.DeleteData(
                table: "students",
                keyColumn: "id_student",
                keyValue: new Guid("01714f78-b877-4bea-937c-3a9d46f42744"));

            migrationBuilder.DeleteData(
                table: "students",
                keyColumn: "id_student",
                keyValue: new Guid("ba724fa7-f516-4075-b38a-8bcb75e82999"));

            migrationBuilder.DeleteData(
                table: "subjects",
                keyColumn: "id_subject",
                keyValue: new Guid("1f2faea8-5c7c-4c3b-a413-5f65648093b5"));

            migrationBuilder.DeleteData(
                table: "subjects",
                keyColumn: "id_subject",
                keyValue: new Guid("e9f7175d-31c4-4f44-ba41-051971eb188e"));

            migrationBuilder.DeleteData(
                table: "modules",
                keyColumn: "id_module",
                keyValue: new Guid("5885367f-ca3f-41e3-b5d5-38551bef1a54"));

            migrationBuilder.DeleteData(
                table: "shifts",
                keyColumn: "id_shift",
                keyValue: new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"));

            migrationBuilder.DeleteData(
                table: "shifts",
                keyColumn: "id_shift",
                keyValue: new Guid("f8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3f"));

            migrationBuilder.DeleteData(
                table: "periods",
                keyColumn: "id_period",
                keyValue: new Guid("3df6d4f7-2d59-4051-9de8-8c4cdc7d3f49"));

            migrationBuilder.DeleteData(
                table: "programs",
                keyColumn: "id_program",
                keyValue: new Guid("0f48b35f-5404-4a5e-a08e-f72c19bf469b"));

            migrationBuilder.DeleteData(
                table: "program_types",
                keyColumn: "id_program_type",
                keyValue: new Guid("a8a8b8e0-8c6d-4b9a-8c1a-9b4e9f3e3e3e"));
        }
    }
}
