Mantenimiento interno: si cambian SGH.Infrastructure/**/Persistence/*.sql,
regenerar Docs/datos/migracion/hoteldb_conglomerado_desde_cero.sql con:
  python3 tools/generar-conglomerado-hoteldb.py
El DBA solo ejecuta el .sql en Docs/datos/migracion/.