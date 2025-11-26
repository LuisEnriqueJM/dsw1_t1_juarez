USE bd_examen_academia;

-- Insertar Niveles Académicos
INSERT INTO niveles_academicos (descripcion, orden) VALUES 
('Básico', 1),
('Intermedio', 2),
('Avanzado', 3),
('Especialización', 4),
('Maestría', 5);

-- Insertar Cursos
INSERT INTO cursos (codigo_curso, nombre_curso, creditos, horas_semanales, nivel_academico_id) VALUES 
('CUR001', 'Introducción a la Programación', 4, 5, 1),
('CUR002', 'Base de Datos I', 4, 4, 1),
('CUR003', 'Desarrollo Web Frontend', 3, 4, 2),
('CUR004', 'Algoritmos y Estructuras de Datos', 5, 6, 2),
('CUR005', 'Sistemas Operativos', 4, 4, 3),
('CUR006', 'Desarrollo Web Backend', 4, 5, 3),
('CUR007', 'Ingeniería de Software', 3, 3, 4),
('CUR008', 'Inteligencia Artificial', 5, 5, 4),
('CUR009', 'Seguridad Informática', 3, 4, 5),
('CUR010', 'Gestión de Proyectos TI', 3, 3, 5);
