using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ArchivosdeAccesoDirecto
{
    public partial class Form1 : Form
    {
        // Clase para representar un registro
        private class Registro
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public int Edad { get; set; }
            public bool Activo { get; set; } = true;

            // Tamaño fijo del registro: 4 + 50 + 4 + 1 = 59 bytes
            public const int TamañoRegistro = 59;

            public byte[] ToBytes()
            {
                byte[] buffer = new byte[TamañoRegistro];

                // ID (4 bytes)
                BitConverter.GetBytes(Id).CopyTo(buffer, 0);

                // Nombre (50 bytes)
                byte[] nombreBytes = Encoding.UTF8.GetBytes(Nombre.PadRight(50).Substring(0, 50));
                nombreBytes.CopyTo(buffer, 4);

                // Edad (4 bytes)
                BitConverter.GetBytes(Edad).CopyTo(buffer, 54);

                // Activo (1 byte)
                buffer[58] = (byte)(Activo ? 1 : 0);

                return buffer;
            }

            public static Registro FromBytes(byte[] buffer)
            {
                if (buffer.Length < TamañoRegistro)
                    return null;

                return new Registro
                {
                    Id = BitConverter.ToInt32(buffer, 0),
                    Nombre = Encoding.UTF8.GetString(buffer, 4, 50).Trim(),
                    Edad = BitConverter.ToInt32(buffer, 54),
                    Activo = buffer[58] == 1
                };
            }

            public override string ToString()
            {
                return $"ID: {Id} | Nombre: {Nombre} | Edad: {Edad} | Estado: {(Activo ? "Activo" : "Eliminado")}";
            }
        }

        private const string ArchivoNombre = "registros.dat";

        public Form1()
        {
            InitializeComponent();
            this.Load += (s, e) =>
            {
                string rutaCompleta = Path.GetFullPath(ArchivoNombre);
                this.Text = $"Gestión de Archivos - {rutaCompleta}";
            };
        }

        // Agregar un nuevo registro
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                Registro registro = new Registro
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Edad = int.Parse(txtEdad.Text),
                    Activo = true
                };

                // Verificar si el ID ya existe
                if (ExisteRegistro(registro.Id, out int posicionExistente))
                {
                    DialogResult resultado = MessageBox.Show(
                        $"Ya existe un registro con ID {registro.Id} en la posición {posicionExistente}.\n\n¿Desea verlo?",
                        "ID Duplicado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        txtPosicion.Text = posicionExistente.ToString();
                        btnLeer_Click(sender, e);
                    }
                    return;
                }

                using (FileStream fs = new FileStream(ArchivoNombre, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    fs.Seek(0, SeekOrigin.End);
                    long posicionNueva = fs.Position / Registro.TamañoRegistro;

                    byte[] buffer = registro.ToBytes();
                    fs.Write(buffer, 0, buffer.Length);

                    MessageBox.Show(
                        $"✓ Registro agregado exitosamente.\n\n" +
                        $"📍 Posición: {posicionNueva}\n" +
                        $"🆔 ID: {registro.Id}\n" +
                        $"👤 Nombre: {registro.Nombre}\n" +
                        $"🎂 Edad: {registro.Edad}",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LimpiarCampos();
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Leer un registro por posición
        private void btnLeer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPosicion.Text))
                {
                    MessageBox.Show(
                        "⚠️ Debe ingresar la POSICIÓN del registro.\n\n" +
                        "💡 SUGERENCIA:\n" +
                        "1. Click en 'Listar Todos' para ver las posiciones\n" +
                        "2. Las posiciones empiezan en 0 (cero)\n" +
                        "3. Si tienes 3 registros, las posiciones son: 0, 1, 2",
                        "Posición requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ActualizarLista();
                    return;
                }

                int posicion = int.Parse(txtPosicion.Text);

                if (!File.Exists(ArchivoNombre))
                {
                    MessageBox.Show(
                        "❌ El archivo no existe.\n\n" +
                        "💡 Primero debe AGREGAR registros.",
                        "Archivo no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using (FileStream fs = new FileStream(ArchivoNombre, FileMode.Open, FileAccess.Read))
                {
                    long totalRegistros = fs.Length / Registro.TamañoRegistro;

                    if (posicion < 0 || posicion >= totalRegistros)
                    {
                        MessageBox.Show(
                            $"❌ Posición inválida: {posicion}\n\n" +
                            $"📊 Total de registros: {totalRegistros}\n" +
                            $"✅ Rango válido: 0 a {totalRegistros - 1}",
                            "Posición fuera de rango",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    fs.Seek(posicion * Registro.TamañoRegistro, SeekOrigin.Begin);

                    byte[] buffer = new byte[Registro.TamañoRegistro];
                    fs.Read(buffer, 0, buffer.Length);

                    Registro registro = Registro.FromBytes(buffer);

                    if (registro != null)
                    {
                        txtId.Text = registro.Id.ToString();
                        txtNombre.Text = registro.Nombre;
                        txtEdad.Text = registro.Edad.ToString();

                        string estado = registro.Activo ? "✓ ACTIVO" : "✗ ELIMINADO";
                        MessageBox.Show(
                            $"📖 Registro leído de la posición {posicion}:\n\n" +
                            $"🆔 ID: {registro.Id}\n" +
                            $"👤 Nombre: {registro.Nombre}\n" +
                            $"🎂 Edad: {registro.Edad}\n" +
                            $"📊 Estado: {estado}",
                            "Registro Encontrado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("La posición debe ser un número entero.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modificar un registro existente
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPosicion.Text))
                {
                    MessageBox.Show(
                        "⚠️ Para MODIFICAR necesitas:\n\n" +
                        "1️⃣ Ingresar la POSICIÓN del registro\n" +
                        "2️⃣ Click en 'Leer' para cargar los datos\n" +
                        "3️⃣ Modificar los campos que desees\n" +
                        "4️⃣ Click en 'Modificar' para guardar",
                        "Posición requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    ActualizarLista();
                    return;
                }

                if (!ValidarCampos())
                    return;

                int posicion = int.Parse(txtPosicion.Text);

                Registro registro = new Registro
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Edad = int.Parse(txtEdad.Text),
                    Activo = true
                };

                if (!File.Exists(ArchivoNombre))
                {
                    MessageBox.Show("El archivo no existe.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (FileStream fs = new FileStream(ArchivoNombre, FileMode.Open, FileAccess.ReadWrite))
                {
                    long totalRegistros = fs.Length / Registro.TamañoRegistro;

                    if (posicion < 0 || posicion >= totalRegistros)
                    {
                        MessageBox.Show(
                            $"Posición inválida. Rango válido: 0 a {totalRegistros - 1}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    fs.Seek(posicion * Registro.TamañoRegistro, SeekOrigin.Begin);

                    byte[] buffer = registro.ToBytes();
                    fs.Write(buffer, 0, buffer.Length);
                }

                MessageBox.Show(
                    $"✓ Registro modificado exitosamente.\n\n" +
                    $"📍 Posición: {posicion}\n" +
                    $"🆔 ID: {registro.Id}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarCampos();
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eliminar un registro (eliminación lógica)
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPosicion.Text))
                {
                    MessageBox.Show(
                        "⚠️ Ingrese la POSICIÓN del registro a eliminar.",
                        "Posición requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    ActualizarLista();
                    return;
                }

                int posicion = int.Parse(txtPosicion.Text);

                if (!File.Exists(ArchivoNombre))
                {
                    MessageBox.Show("El archivo no existe.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (FileStream fs = new FileStream(ArchivoNombre, FileMode.Open, FileAccess.ReadWrite))
                {
                    long totalRegistros = fs.Length / Registro.TamañoRegistro;

                    if (posicion < 0 || posicion >= totalRegistros)
                    {
                        MessageBox.Show(
                            $"Posición inválida. Rango válido: 0 a {totalRegistros - 1}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    fs.Seek(posicion * Registro.TamañoRegistro, SeekOrigin.Begin);
                    byte[] buffer = new byte[Registro.TamañoRegistro];
                    fs.Read(buffer, 0, buffer.Length);

                    Registro registro = Registro.FromBytes(buffer);

                    if (!registro.Activo)
                    {
                        MessageBox.Show("Este registro ya está eliminado.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DialogResult confirmar = MessageBox.Show(
                        $"¿Eliminar este registro?\n\n" +
                        $"📍 Posición: {posicion}\n" +
                        $"🆔 ID: {registro.Id}\n" +
                        $"👤 Nombre: {registro.Nombre}",
                        "Confirmar eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmar == DialogResult.No)
                        return;

                    registro.Activo = false;

                    fs.Seek(posicion * Registro.TamañoRegistro, SeekOrigin.Begin);
                    buffer = registro.ToBytes();
                    fs.Write(buffer, 0, buffer.Length);
                }

                MessageBox.Show($"✓ Registro eliminado (posición {posicion})", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Métodos auxiliares
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Complete todos los campos (ID, Nombre, Edad).", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtId.Text, out _) || !int.TryParse(txtEdad.Text, out _))
            {
                MessageBox.Show("ID y Edad deben ser números válidos.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtEdad.Clear();
            txtPosicion.Clear();
            txtId.Focus();
        }

        private void ActualizarLista()
        {
            lstRegistros.Items.Clear();

            if (!File.Exists(ArchivoNombre))
            {
                lstRegistros.Items.Add("╔═══════════════════════════════════════════════╗");
                lstRegistros.Items.Add("║  📁 No hay archivo de datos                  ║");
                lstRegistros.Items.Add("║                                               ║");
                lstRegistros.Items.Add("║  💡 Para empezar:                            ║");
                lstRegistros.Items.Add("║     1. Llena ID, Nombre y Edad              ║");
                lstRegistros.Items.Add("║     2. Click en 'Agregar'                    ║");
                lstRegistros.Items.Add("╚═══════════════════════════════════════════════╝");
                return;
            }

            try
            {
                using (FileStream fs = new FileStream(ArchivoNombre, FileMode.Open, FileAccess.Read))
                {
                    long totalRegistros = fs.Length / Registro.TamañoRegistro;

                    if (totalRegistros == 0)
                    {
                        lstRegistros.Items.Add("No hay registros en el archivo.");
                        return;
                    }

                    int activos = 0;
                    int eliminados = 0;

                    // Primer paso: contar registros
                    for (int i = 0; i < totalRegistros; i++)
                    {
                        byte[] buffer = new byte[Registro.TamañoRegistro];
                        fs.Read(buffer, 0, buffer.Length);
                        Registro registro = Registro.FromBytes(buffer);

                        if (registro != null)
                        {
                            if (registro.Activo)
                                activos++;
                            else
                                eliminados++;
                        }
                    }

                    lstRegistros.Items.Add("╔═════════════════════════════════════════════════════╗");
                    lstRegistros.Items.Add($"║  📊 REGISTROS ACTIVOS: {activos}");
                    if (eliminados > 0)
                        lstRegistros.Items.Add($"║  🗑️  Registros eliminados: {eliminados} (ocultos)");
                    lstRegistros.Items.Add("╠═════════════════════════════════════════════════════╣");
                    lstRegistros.Items.Add("║  💡 La POSICIÓN es el número [0], [1], [2]...");
                    lstRegistros.Items.Add("╚═════════════════════════════════════════════════════╝");
                    lstRegistros.Items.Add("");

                    if (activos == 0)
                    {
                        lstRegistros.Items.Add("No hay registros activos.");
                        return;
                    }

                    // Segundo paso: mostrar solo activos
                    fs.Seek(0, SeekOrigin.Begin);
                    for (int i = 0; i < totalRegistros; i++)
                    {
                        byte[] buffer = new byte[Registro.TamañoRegistro];
                        fs.Read(buffer, 0, buffer.Length);

                        Registro registro = Registro.FromBytes(buffer);

                        if (registro != null && registro.Activo)
                        {
                            lstRegistros.Items.Add($"[{i}] ✓ | ID: {registro.Id} | {registro.Nombre} | {registro.Edad} años");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ExisteRegistro(int id, out int posicion)
        {
            posicion = -1;

            if (!File.Exists(ArchivoNombre))
                return false;

            try
            {
                using (FileStream fs = new FileStream(ArchivoNombre, FileMode.Open, FileAccess.Read))
                {
                    long totalRegistros = fs.Length / Registro.TamañoRegistro;

                    for (int i = 0; i < totalRegistros; i++)
                    {
                        byte[] buffer = new byte[Registro.TamañoRegistro];
                        fs.Read(buffer, 0, buffer.Length);

                        Registro registro = Registro.FromBytes(buffer);

                        if (registro != null && registro.Id == id && registro.Activo)
                        {
                            posicion = i;
                            return true;
                        }
                    }
                }
            }
            catch
            {
                return false;
            }

            return false;
        }
    }
}