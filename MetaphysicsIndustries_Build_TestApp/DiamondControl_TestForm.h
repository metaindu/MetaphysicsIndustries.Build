#pragma once

using namespace System;
using namespace System::ComponentModel;
//using namespace System::Collections;
using namespace System::Windows::Forms;
using namespace System::Data;
using namespace System::Drawing;


namespace MetaphysicsIndustries_Build_TestApp {

	/// <summary>
	/// Summary for DiamondControl_TestForm
	///
	/// WARNING: If you change the name of this class, you will need to change the
	///          'Resource File Name' property for the managed resource compiler tool
	///          associated with all .resx files this class depends on.  Otherwise,
	///          the designers will not be able to interact properly with localized
	///          resources associated with this form.
	/// </summary>
	public ref class DiamondControl_TestForm : public System::Windows::Forms::Form
	{
	public:
		DiamondControl_TestForm(void)
		{
			InitializeComponent();
			//
			//TODO: Add the constructor code here
			//
		}

	protected:
		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		~DiamondControl_TestForm()
		{
			if (components)
			{
				delete components;
			}
		}
	private: MetaphysicsIndustries::Build::DiamondControl^  diamondControl1;
	protected: 
	private: System::ComponentModel::IContainer^  components;

	private:
		/// <summary>
		/// Required designer variable.
		/// </summary>


#pragma region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		void InitializeComponent(void)
		{
			this->components = (gcnew System::ComponentModel::Container());
			this->diamondControl1 = (gcnew MetaphysicsIndustries::Build::DiamondControl());
			this->SuspendLayout();
			// 
			// diamondControl1
			// 
			this->diamondControl1->BackColor = System::Drawing::Color::White;
			this->diamondControl1->BorderStyle = System::Windows::Forms::BorderStyle::Fixed3D;
			this->diamondControl1->Dock = System::Windows::Forms::DockStyle::Fill;
			this->diamondControl1->Location = System::Drawing::Point(0, 0);
			this->diamondControl1->Name = L"diamondControl1";
			this->diamondControl1->Size = System::Drawing::Size(292, 273);
			this->diamondControl1->TabIndex = 0;
			// 
			// DiamondControl_TestForm
			// 
			this->AutoScaleDimensions = System::Drawing::SizeF(6, 13);
			this->AutoScaleMode = System::Windows::Forms::AutoScaleMode::Font;
			this->ClientSize = System::Drawing::Size(292, 273);
			this->Controls->Add(this->diamondControl1);
			this->Name = L"DiamondControl_TestForm";
			this->Text = L"DiamondControl_TestForm";
			this->ResumeLayout(false);

		}
#pragma endregion
	};
}
