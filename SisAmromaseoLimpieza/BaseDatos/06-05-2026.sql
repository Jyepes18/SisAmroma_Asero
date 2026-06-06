create table abono
(
    id          serial primary key,
    deuda_id    int,
    monto       float,
    fecha_abono date,
    constraint fk_deuda foreign key (deuda_id) references deuda (id)
);        