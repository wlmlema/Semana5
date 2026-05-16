using ejercicioS5.models;
using ejercicioS5.Repositories;

namespace ejercicioS5.Views;

public partial class vPersona : ContentPage
{
    public vPersona()
    {
        InitializeComponent();
    }

    // ✅ AGREGAR
    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            lblStatus.Text = "El nombre es requerido";
            lblStatus.TextColor = Colors.Red;
            return;
        }

        App.PersonRepo.AddNewPerson(txtName.Text);
        lblStatus.Text = App.PersonRepo.Status;
        lblStatus.TextColor = Colors.Green;

        txtName.Text = "";
        txtId.Text = "";

       
        btnListar_Clicked(sender, e);
    }

    // ✅ LISTAR
    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        List<Persona> people = App.PersonRepo.GetAllperson();

        listaPersonas.ItemsSource = people;

        lblStatus.Text = $"Total: {people.Count} personas";
        lblStatus.TextColor = Colors.Blue;
    }

    // ✅ ACTUALIZAR 
    private void btnActualizar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";

        if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
        {
            lblStatus.Text = "Selecciona una persona de la lista primero";
            lblStatus.TextColor = Colors.Red;
            return;
        }

        try
        {
            int id = int.Parse(txtId.Text);

            // Obtener la persona existente
            var persona = App.PersonRepo.GetPersonById(id);

            if (persona != null)
            {
                // Actualizar solo el nombre
                persona.Name = txtName.Text;

                // Guardar cambios
                App.PersonRepo.UpdatePerson(persona);

                lblStatus.Text = App.PersonRepo.Status;
                lblStatus.TextColor = Colors.Green;

                // Limpiar campos y refrescar lista
                txtName.Text = "";
                txtId.Text = "";
                btnListar_Clicked(sender, e);
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "ERROR: " + ex.Message;
            lblStatus.TextColor = Colors.Red;
        }
    }

    // ✅ ELIMINAR 
    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";

        if (string.IsNullOrWhiteSpace(txtId.Text))
        {
            lblStatus.Text = "Selecciona una persona de la lista primero";
            lblStatus.TextColor = Colors.Red;
            return;
        }

        try
        {
            int id = int.Parse(txtId.Text);

          
            bool confirm = await DisplayAlert("Confirmar",
                $"¿Estás seguro de eliminar la persona ID {id}?",
                "Sí", "No");

            if (confirm)
            {
                App.PersonRepo.DeletePerson(id);

                lblStatus.Text = App.PersonRepo.Status;
                lblStatus.TextColor = Colors.Green;

                // Limpiar campos y refrescar lista
                txtName.Text = "";
                txtId.Text = "";
                btnListar_Clicked(sender, e);
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "ERROR: " + ex.Message;
            lblStatus.TextColor = Colors.Red;
        }
    }

    private void listaPersonas_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Persona personaSeleccionada)
        {
            txtId.Text = personaSeleccionada.Id.ToString();
            txtName.Text = personaSeleccionada.Name;
        }
    }
}