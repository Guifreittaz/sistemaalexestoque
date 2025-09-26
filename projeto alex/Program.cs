using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ControleDeEstoque
{
    static class Program
    {
        // Lista que armazena os produtos
        static List<Produto> produtos = new List<Produto>();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Form principal
            Form form = new Form
            {
                Text = "Controle de Estoque",
                Width = 600,
                Height = 400
            };

            // Componentes da interface
            Label lblNome = new Label() { Text = "Nome:", Left = 10, Top = 20, Width = 50 };
            TextBox txtNome = new TextBox() { Left = 70, Top = 20, Width = 150 };

            Label lblPreco = new Label() { Text = "Preço:", Left = 240, Top = 20, Width = 50 };
            TextBox txtPreco = new TextBox() { Left = 300, Top = 20, Width = 100 };

            Label lblQtd = new Label() { Text = "Quantidade:", Left = 410, Top = 20, Width = 80 };
            TextBox txtQtd = new TextBox() { Left = 500, Top = 20, Width = 50 };

            Button btnAdicionar = new Button() { Text = "Cadastrar Produto", Left = 10, Top = 60, Width = 150 };
            Button btnIncrementar = new Button() { Text = "Incrementar", Left = 170, Top = 60, Width = 100 };
            Button btnDecrementar = new Button() { Text = "Decrementar", Left = 280, Top = 60, Width = 100 };

            ListBox lstProdutos = new ListBox() { Left = 10, Top = 100, Width = 560, Height = 230 };

            // Evento: cadastrar novo produto
            btnAdicionar.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                    !decimal.TryParse(txtPreco.Text, out decimal preco) ||
                    !int.TryParse(txtQtd.Text, out int quantidade))
                {
                    MessageBox.Show("Preencha os campos corretamente!");
                    return;
                }

                Produto p = new Produto { Nome = txtNome.Text, Preco = preco, Quantidade = quantidade };
                produtos.Add(p);
                AtualizarLista(lstProdutos);
                txtNome.Clear();
                txtPreco.Clear();
                txtQtd.Clear();
            };

            // Evento: incrementar quantidade
            btnIncrementar.Click += (s, e) =>
            {
                if (lstProdutos.SelectedItem is Produto selecionado)
                {
                    selecionado.Quantidade++;
                    AtualizarLista(lstProdutos);
                }
                else
                {
                    MessageBox.Show("Selecione um produto!");
                }
            };

            // Evento: decrementar quantidade
            btnDecrementar.Click += (s, e) =>
            {
                if (lstProdutos.SelectedItem is Produto selecionado)
                {
                    if (selecionado.Quantidade > 0)
                        selecionado.Quantidade--;
                    else
                        MessageBox.Show("Quantidade já está zerada!");

                    AtualizarLista(lstProdutos);
                }
                else
                {
                    MessageBox.Show("Selecione um produto!");
                }
            };

            // Adiciona os controles ao form
            form.Controls.Add(lblNome);
            form.Controls.Add(txtNome);
            form.Controls.Add(lblPreco);
            form.Controls.Add(txtPreco);
            form.Controls.Add(lblQtd);
            form.Controls.Add(txtQtd);
            form.Controls.Add(btnAdicionar);
            form.Controls.Add(btnIncrementar);
            form.Controls.Add(btnDecrementar);
            form.Controls.Add(lstProdutos);

            Application.Run(form);
        }

        // Classe Produto
        class Produto
        {
            public string Nome { get; set; }
            public decimal Preco { get; set; }
            public int Quantidade { get; set; }

            public override string ToString()
            {
                return $"{Nome} | Preço: R${Preco:F2} | Qtd: {Quantidade}";
            }
        }

        // Atualiza o ListBox
        static void AtualizarLista(ListBox lst)
        {
            lst.Items.Clear();
            foreach (var p in produtos)
                lst.Items.Add(p);
        }
    }
}
