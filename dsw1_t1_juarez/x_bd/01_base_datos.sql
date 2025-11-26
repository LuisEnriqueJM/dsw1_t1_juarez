-- base de datos
-- 1. CreaciÃ³n de la base de datos
CREATE DATABASE IF NOT EXISTS bd_examen_academia;
USE bd_examen_academia;

-- 2. Crear un usuario=luis + password=password
CREATE USER IF NOT EXISTS 'luis'@'localhost' IDENTIFIED BY 'password';
-- 3. Asignar privilegios
GRANT ALL PRIVILEGES ON bd_examen_academia.* TO 'luis'@'localhost';
-- 4. Aplicar los cambios
FLUSH PRIVILEGES;


