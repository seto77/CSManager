# Interoperación

CSManager puede intercambiar datos de cristales con programas relacionados como PDIndexer o ReciPro.

## Transferencia automática al seleccionar

Cuando selecciona un cristal en la [tabla de la base de datos](2-database-table.md), si PDIndexer o ReciPro están en ejecución, la información de ese cristal se transfiere automáticamente a través del portapapeles. Con solo seleccionar un cristal en CSManager, puede cargar ese mismo cristal en el programa de destino.

Utilice la versión actual de todos estos programas. Las versiones publicadas a partir de diciembre de 2026 (con la base de datos cdb4) y las anteriores no pueden intercambiar cristales.

También puede enviar el cristal actual haciendo clic con el botón derecho en la [información de cristales](4-crystal-information/index.md) y eligiendo `Send this crystal to other software`.

## Importación de la lista de cristales

Desde `Importar datos de cristales PDI (*.xml)` del menú `Archivo` puede leer una lista de cristales (`*.xml`) de PDIndexer o ReciPro (consulte [Importación y exportación](5-import-export.md)).
