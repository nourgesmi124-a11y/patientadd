Module Patients 'Module pour gérer les patients
    Public Structure patientss 'Structure pour stocker les informations des patients
        Dim code As Integer
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
    End Structure

    Public liste As New List(Of patientss) 'Liste pour stocker les patients

    Public Sub ajouterPatient(p As patientss) 'Procédure pour ajouter un patient à la liste
        If liste Is Nothing Then 'list fera 
            liste = New List(Of patientss)
        End If
        p.code = liste.Count 'Attribution d'un code unique basé sur le nombre de patients existants
        liste.Add(p) 'Ajout du patient à la liste
    End Sub
End Module



Public Class Form1 'Formulaire principal pour gérer l'interface utilisateur
    Private Sub Patient_Load(sender As Object, e As EventArgs) Handles MyBase.Load 'Événement de chargement du formulaire showant la date actuelle 
        Label1.Text = Date.Today.ToLongDateString()
    End Sub

    Private Sub BtnAjouter_Click(sender As Object, e As EventArgs) Handles BtnAjouter.Click 'Bouton pour ajouter un patient
        If String.IsNullOrWhiteSpace(txtnom.Text) Then
            ErrorProvider1.SetError(txtnom, "Nom Invalide")
        End If
        If String.IsNullOrWhiteSpace(txtprenom.Text) Then
            ErrorProvider1.SetError(txtprenom, "Nom Invalide")
        End If
        Dim p As patientss 'Création d'une nouvelle instance de patientss
        p.age = CInt(txtage.Text) 'Conversion de l'âge en entier
        p.nom = Me.txtnom.Text 'Assignation des valeurs des champs de texte aux propriétés du patient
        p.prenom = txtprenom.Text 'Assignation des valeurs des champs de texte aux propriétés du patient
        ajouterPatient(p) 'Appel de la procédure pour ajouter le patient à la liste
        init() 'Initialisation des champs de texte
        MAJ_DGV() ' Mise à jour de la DataGridView pour afficher la liste des patients
    End Sub
    Private Sub init() 'Procédure pour initialiser les champs de texte
        txtage.ResetText() 'Réinitialisation du champ d'âge
        txtnom.Clear() 'Réinitialisation du champ de nom
        txtprenom.Clear() 'Réinitialisation du champ de prénom
    End Sub
    Private Sub MAJ_DGV() 'Procédure pour mettre à jour la DataGridView avec la liste des patients
        Datalist.Rows.Clear() 'Effacement des lignes existantes dans la DataGridView
        For Each p As patientss In liste 'Boucle à travers chaque patient dans la liste
            Datalist.Rows.Add(p.code, p.nom, p.prenom, p.age) 'Ajout d'une nouvelle ligne à la DataGridView avec les informations du patient
        Next
    End Sub
    Private Sub txtnom_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnom.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " " Then
            e.Handled = True
        End If

    End Sub
    Private Sub txtprenom_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtprenom.KeyPress 'validation pour n'accepter que les lettres et les espaces
        If Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " " Then 'take only letters and spaces
            e.Handled = True 'ignore the input
        End If
    End Sub
    'bouton quitter
    Private Sub BtnQuitter_Click(sender As Object, e As EventArgs) Handles BtnQuitter.Click
        Me.Close() 'Ferme le formulaire actuel
    End Sub
    'bouton supprimer

    Private Sub btnsuprim_Click(sender As Object, e As EventArgs) Handles btnsuprim.Click 'Bouton pour supprimer un patient (supprimer la ligne sélectionnée dans la DataGridView)
        If Datalist.SelectedRows.Count > 0 Then 'Vérifie si une ligne est sélectionnée dans la DataGridView
            Dim code As Integer = CInt(Datalist.SelectedRows(0).Cells(0).Value) 'Récupère le code du patient sélectionné
            Dim patientASupprimer As patientss? = liste.Find(Function(p) p.code = code) 'Trouve le patient correspondant dans la liste
            If patientASupprimer.HasValue Then
                liste.Remove(patientASupprimer.Value) 'Supprime le patient de la liste
                MAJ_DGV() 'Met à jour la DataGridView pour refléter la suppression
            End If
        Else
            MessageBox.Show("Veuillez sélectionner un patient à supprimer.") 'Message d'erreur si aucune ligne n'est sélectionnée
        End If
    End Sub
End Class

