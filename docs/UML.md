# VetCare : Diagramme de classes UML

```mermaid
classDiagram
    class StatutConsultation {
        <<enumeration>>
        Planifiee
        Terminee
        Annulee
    }
    class Personne {
        <<abstract>>
        +int Id
        +string Nom
        +string Prenom
        +string Telephone
        +string Email
        +string NomComplet
    }
    class Proprietaire {
        +string Adresse
        +DateTime DateInscription
    }
    class Veterinaire {
        +string Matricule
        +string Specialite
    }
    class Animal {
        +int Id
        +string Nom
        +string Espece
        +string? Race
        +DateTime DateNaissance
        +decimal PoidsKg
        +string? NumeroPuce
        +int ProprietaireId
        +string AgeFormate
    }
    class Consultation {
        +int Id
        +int AnimalId
        +int VeterinaireId
        +DateTime DateHeure
        +string Motif
        +string? Diagnostic
        +string? Traitement
        +decimal MontantTotal
        +StatutConsultation Statut
    }
    Personne <|-- Proprietaire
    Personne <|-- Veterinaire
    Proprietaire "1" --> "0..*" Animal : possède
    Animal "1" --> "0..*" Consultation : fait l'objet de
    Veterinaire "1" --> "0..*" Consultation : réalise
    Consultation --> StatutConsultation
```
