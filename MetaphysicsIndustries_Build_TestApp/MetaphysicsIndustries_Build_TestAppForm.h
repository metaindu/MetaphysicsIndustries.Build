#pragma once

#include "ObjectPropertiesControl.h"

using namespace System;
using namespace System::ComponentModel;
//using namespace System::Collections;
using namespace System::Windows::Forms;
using namespace System::Data;
using namespace System::Drawing;


namespace MetaphysicsIndustries_Build_TestApp {

	/// <summary>
	/// Summary for MetaphysicsIndustries_Build_TestAppForm
	///
	/// WARNING: If you change the name of this class, you will need to change the
	///          'Resource File Name' property for the managed resource compiler tool
	///          associated with all .resx files this class depends on.  Otherwise,
	///          the designers will not be able to interact properly with localized
	///          resources associated with this form.
	/// </summary>
	public ref class MetaphysicsIndustries_Build_TestAppForm : public System::Windows::Forms::Form
	{
	public:
		MetaphysicsIndustries_Build_TestAppForm(void)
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
		~MetaphysicsIndustries_Build_TestAppForm()
		{
			if (components)
			{
				delete components;
			}
		}
	private: System::Windows::Forms::TextBox^  textBox1;
	protected: 

	protected: 

	private:
		/// <summary>
		/// Required designer variable.
		/// </summary>
		System::ComponentModel::Container ^components;

#pragma region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		void InitializeComponent(void)
		{
			this->textBox1 = (gcnew System::Windows::Forms::TextBox());
			this->SuspendLayout();
			// 
			// textBox1
			// 
			this->textBox1->Dock = System::Windows::Forms::DockStyle::Fill;
			this->textBox1->Location = System::Drawing::Point(0, 0);
			this->textBox1->Multiline = true;
			this->textBox1->Name = L"textBox1";
			this->textBox1->ScrollBars = System::Windows::Forms::ScrollBars::Both;
			this->textBox1->Size = System::Drawing::Size(292, 273);
			this->textBox1->TabIndex = 0;
			this->textBox1->DoubleClick += gcnew System::EventHandler(this, &MetaphysicsIndustries_Build_TestAppForm::textBox1_DoubleClick);
			// 
			// MetaphysicsIndustries_Build_TestAppForm
			// 
			this->AutoScaleDimensions = System::Drawing::SizeF(6, 13);
			this->AutoScaleMode = System::Windows::Forms::AutoScaleMode::Font;
			this->ClientSize = System::Drawing::Size(292, 273);
			this->Controls->Add(this->textBox1);
			this->Name = L"MetaphysicsIndustries_Build_TestAppForm";
			this->Text = L"MetaphysicsIndustries_Build_TestAppForm";
			this->Load += gcnew System::EventHandler(this, &MetaphysicsIndustries_Build_TestAppForm::MetaphysicsIndustries_Build_TestAppForm_Load);
			this->ResumeLayout(false);
			this->PerformLayout();

		}
#pragma endregion

	public:

		virtual property ObjectPropertiesControl^ TheControl
		{
			ObjectPropertiesControl^ get(void);
			void set(ObjectPropertiesControl^);
		}

	protected:

		ObjectPropertiesControl^	thecontrol;

	private:

		System::Void MetaphysicsIndustries_Build_TestAppForm_Load(System::Object^  sender, System::EventArgs^  e);
		System::Void textBox1_DoubleClick(System::Object^  sender, System::EventArgs^  e);

	};
}
