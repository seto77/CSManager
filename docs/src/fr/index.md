# Manuel de CSManager

CSManager est une application de bureau Windows permettant de rechercher, consulter, modifier et exporter les structures cristallines fournies par l'American Mineralogist Crystal Structure Database (AMCSD) et la Crystallography Open Database (COD). Il intègre la base AMCSD comptant environ 20 000 entrées et permet en outre de récupérer à la demande la base COD, qui dépasse les 500 000 entrées. Les cristaux chargés peuvent être importés et exportés aux formats CIF / AMC, et le cristal sélectionné peut être transféré vers des logiciels associés tels que PDIndexer ou ReciPro pour assurer l'interopérabilité.

## Licence et environnement d'exécution

Ce logiciel est distribué gratuitement sous [licence MIT](https://github.com/seto77/CSManager/blob/master/LICENSE.md). Vous êtes libre de le copier, le distribuer, le modifier ou l'utiliser à des fins commerciales, mais lors d'une redistribution vous devez inclure la mention de copyright ainsi que le texte intégral de la licence. Ce logiciel est fourni sans aucune garantie, et l'auteur ne saurait être tenu responsable de tout problème résultant de son utilisation.

Le prérequis ci-dessous concerne les compilations issues de cet arbre source (.NET 11). Pour une version publiée, suivez le prérequis indiqué pour cette version. Les archives ZIP portables incluent le runtime.

Son exécution requiert un système d'exploitation Windows capable de faire fonctionner **.NET Desktop Runtime 11**.

Pour toute remarque ou demande, contactez-nous par courriel (seto.y@omu.ac.jp) ou via les [Issues](https://github.com/seto77/CSManager/issues) GitHub.

## Pages principales

- [Fenêtre principale](0-main-window.md)
- [Chargement de la base de données](1-database-loading.md)
- [Liste des cristaux](2-database-table.md)
- [Recherche](3-search.md)
- [Informations cristallines](4-crystal-information/index.md)
- [Importation et exportation](5-import-export.md)
- [Interopérabilité](6-interoperation.md)
- [Options et langue](7-options-language.md)
- [Dépannage](troubleshooting.md)
- [Notes de version](release-notes.md)
