-- 1. Tabla de Roles (Referenciada por Usuario)
CREATE TABLE Rol (
    id SERIAL PRIMARY KEY,
    rol VARCHAR(50) NOT NULL
);

-- 2. Tabla de Usuarios
CREATE TABLE Usuario (
    id SERIAL PRIMARY KEY,
    nombres VARCHAR(100),
    apellidos VARCHAR(100),
    empresa VARCHAR(100),
    documento VARCHAR(20) UNIQUE,
    correo VARCHAR(100),
    contrasena varchar(255),
    telefono VARCHAR(20),
    ubicacion VARCHAR(255),
    rol_id INT,
    CONSTRAINT fk_usuario_rol FOREIGN KEY (rol_id) REFERENCES Rol(id)
);

-- 3. Tabla de Productos (Referenciada por Detalle-Deuda y Pedido)
CREATE TABLE Producto (
    id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    presentacion VARCHAR(50) NOT NULL,
    precio_unitario DECIMAL(12, 2) NOT NULL
);

-- 4. Tabla de Facturas (Referenciada por Deuda)
CREATE TABLE Factura (
    id SERIAL PRIMARY KEY,
    secuencia INT,
    factura BYTEA 
);

-- 5. Tabla de Pedidos (Referenciada por Deuda)
CREATE TABLE Pedido (
    id SERIAL PRIMARY KEY,
    usuario_id INT,
    estado VARCHAR(50),
    constraint fk_pedido_usuario FOREIGN KEY (usuario_id) REFERENCES Usuario(id)
);

CREATE TABLE Detalle_Pedido (
    id SERIAL PRIMARY KEY,
    pedido_id INT,
    producto_id INT,
    cantidad INT,
    constraint fk_detalle_pedido FOREIGN KEY (pedido_id) REFERENCES Pedido(id) ON DELETE CASCADE,
    constraint fk_detalle_producto FOREIGN KEY (producto_id) REFERENCES Producto(id)
);

-- 6. Tabla de Deuda
CREATE TABLE Deuda (
    id SERIAL PRIMARY KEY,
    usuario_id INT,
    fecha TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    estado VARCHAR(50),
    pedido_id INT,
    total DECIMAL(12, 2),
    factura_id INT,
    CONSTRAINT fk_deuda_usuario FOREIGN KEY (usuario_id) REFERENCES Usuario(id),
    CONSTRAINT fk_deuda_pedido FOREIGN KEY (pedido_id) REFERENCES Pedido(id),
    CONSTRAINT fk_deuda_factura FOREIGN KEY (factura_id) REFERENCES Factura(id)
);

-- 7. Tabla Detalle-Deuda (Relación muchos a muchos / composición)
CREATE TABLE Detalle_Deuda (
    id SERIAL PRIMARY KEY,
    deuda_id INT,
    producto_id INT,
    precio DECIMAL(12, 2),
    cantidad INT,
    CONSTRAINT fk_detalle_deuda FOREIGN KEY (deuda_id) REFERENCES Deuda(id) ON DELETE CASCADE,
    CONSTRAINT fk_detalle_producto FOREIGN KEY (producto_id) REFERENCES Producto(id)
);

