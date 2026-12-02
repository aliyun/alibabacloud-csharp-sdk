// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class SubmitSmsQualificationRequest : TeaModel {
        /// <summary>
        /// <para>The validity period of the administrator&quot;s ID card. Format: YYYY-MM-DD~YYYY-MM-DD.</para>
        /// <remarks>
        /// <para>If the ID card has a long-term validity period, you can enter 2099-12-31 as the end date.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01~2033-01-01</para>
        /// </summary>
        [NameInMap("AdminIDCardExpDate")]
        [Validation(Required=false)]
        public string AdminIDCardExpDate { get; set; }

        /// <summary>
        /// <para>The front-side photo of the administrator&quot;s ID card (the side with the national emblem). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Enter the file path parameter of the file uploaded to OSS. The name of the file to be uploaded cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects</a>.</para>
        /// <remarks>
        /// <para>Notice: 
        /// The color original of the certificate does not need to be stamped. If you upload a photocopy or a black-and-white photo, you must affix the official red seal of the enterprise on the photocopy and upload the photo.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("AdminIDCardFrontFace")]
        [Validation(Required=false)]
        public string AdminIDCardFrontFace { get; set; }

        /// <summary>
        /// <para>The ID card number of the administrator.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>511391********5123</para>
        /// </summary>
        [NameInMap("AdminIDCardNo")]
        [Validation(Required=false)]
        public string AdminIDCardNo { get; set; }

        /// <summary>
        /// <para>The back-side photo of the administrator&quot;s ID card (the side with the portrait). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Enter the file path parameter of the file uploaded to OSS. The name of the file to be uploaded cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects</a>.</para>
        /// <remarks>
        /// <para>Notice: 
        /// The color original of the certificate does not need to be stamped. If you upload a photocopy or a black-and-white photo, you must affix the official red seal of the enterprise on the photocopy and upload the photo.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("AdminIDCardPic")]
        [Validation(Required=false)]
        public string AdminIDCardPic { get; set; }

        /// <summary>
        /// <para>The type of the administrator&quot;s ID card. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>identityCard: Resident identity card.</description></item>
        /// <item><description>passport: Passport.</description></item>
        /// <item><description>homeReturnPermit: Mainland Travel Permit for Hong Kong and Macao Residents.</description></item>
        /// <item><description>TaiwanCompatriotPermit: Mainland Travel Permit for Taiwan Residents.</description></item>
        /// <item><description>residencePermit: Residence Permit for Hong Kong, Macao, and Taiwan Residents.</description></item>
        /// <item><description>other: Other.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>identityCard</para>
        /// </summary>
        [NameInMap("AdminIDCardType")]
        [Validation(Required=false)]
        public string AdminIDCardType { get; set; }

        /// <summary>
        /// <para>The name of the administrator. The length cannot exceed 50 characters. <b>Under the current <a href="https://help.aliyun.com/document_detail/2873145.html">real-name registration requirements for SMS signatures</a>, if the same administrator applies for qualifications for multiple different enterprises, the registration will fail. Ensure one administrator per enterprise to improve the registration success rate.</b></para>
        /// <remarks>
        /// <para>The administrator (also known as the handler) refers to the person who logs on to the Alibaba Cloud account and manages the SMS business. Generally, this is the operations personnel who manages the qualifications, signatures, and templates under this Alibaba Cloud account and sends SMS messages, and whose mobile phone number can receive verification codes. The administrator is not necessarily the administrator of this Alibaba Cloud account, and the administrator can be the same person as the legal person of the enterprise.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Li Hua</para>
        /// </summary>
        [NameInMap("AdminName")]
        [Validation(Required=false)]
        public string AdminName { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the administrator. Format: +, +86, 0086, 86, or a mobile phone number without any prefix, such as 1390000****.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>137****1234</para>
        /// </summary>
        [NameInMap("AdminPhoneNo")]
        [Validation(Required=false)]
        public string AdminPhoneNo { get; set; }

        /// <summary>
        /// <para>The enterprise business license information. This parameter is required when <c>UseBySelf</c> is set to <c>false</c> (third-party use).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>According to the real-name registration and regulatory requirements of carriers, provide the relevant field information. Otherwise, the probability of review failure or carrier registration failure significantly increases.</description></item>
        /// </list>
        /// </remarks>
        /// </summary>
        [NameInMap("BusinessLicensePics")]
        [Validation(Required=false)]
        public List<SubmitSmsQualificationRequestBusinessLicensePics> BusinessLicensePics { get; set; }
        public class SubmitSmsQualificationRequestBusinessLicensePics : TeaModel {
            /// <summary>
            /// <para>The business license image. Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Enter the file path parameter of the file uploaded to OSS. The name of the file to be uploaded cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects</a>.</para>
            /// <remarks>
            /// <para>Notice: </para>
            /// </remarks>
            /// <para>The color original of the certificate does not need to be stamped. If you upload a photocopy or a black-and-white photo, you must affix the official red seal of the enterprise on the photocopy and upload the photo.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456/111.png</para>
            /// </summary>
            [NameInMap("LicensePic")]
            [Validation(Required=false)]
            public string LicensePic { get; set; }

            /// <summary>
            /// <para>The type of the business license. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>socialCreditLicense: Unified social credit code certificate.</description></item>
            /// <item><description>businessLicense: Enterprise business license.</description></item>
            /// <item><description>signLegalLicense: Legal person certificate of a public institution.</description></item>
            /// <item><description>otherLicense: Other.</description></item>
            /// </list>
            /// <para>Select one type to upload. The certificate must contain the enterprise name, unified social credit code, and certificate validity period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>businessLicense</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The validity period of the business license. Format: YYYY-MM-DD~YYYY-MM-DD.</para>
        /// <remarks>
        /// <para>If the certificate has a long-term validity period, you can enter 2099-12-31 as the end date.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01~2033-01-01</para>
        /// </summary>
        [NameInMap("BussinessLicenseExpDate")]
        [Validation(Required=false)]
        public string BussinessLicenseExpDate { get; set; }

        /// <summary>
        /// <para>The mobile phone verification code. Call the <a href="~~RequiredPhoneCode~~">RequiredPhoneCode</a> operation and pass in the <b>administrator&quot;s mobile phone number</b>, and then enter the received SMS verification code here.</para>
        /// <remarks>
        /// <para>You can use <a href="~~ValidPhoneCode~~">ValidPhoneCode</a> to verify whether the SMS verification code is correct before passing it in.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("CertifyCode")]
        [Validation(Required=false)]
        public string CertifyCode { get; set; }

        /// <summary>
        /// <para>The enterprise name. Supported symbols include the middle dot <c>·</c>, Chinese brackets <c>【】</c> and <c>（）</c>, English parentheses <c>()</c>, and spaces. Other symbols or pure digits are not allowed. The length cannot exceed 150 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Communications Co., Ltd</para>
        /// </summary>
        [NameInMap("CompanyName")]
        [Validation(Required=false)]
        public string CompanyName { get; set; }

        /// <summary>
        /// <para>The type of the enterprise. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>COMPANY: Enterprise.</para>
        /// </description></item>
        /// <item><description><para>NON_PROFIT_ORGANIZATION: Government agency or public institution.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>COMPANY</para>
        /// </summary>
        [NameInMap("CompanyType")]
        [Validation(Required=false)]
        public string CompanyType { get; set; }

        /// <summary>
        /// <para>The ID card number of the legal representative.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>511391********5123</para>
        /// </summary>
        [NameInMap("LegalPersonIDCardNo")]
        [Validation(Required=false)]
        public string LegalPersonIDCardNo { get; set; }

        /// <summary>
        /// <para>The type of the legal representative&quot;s ID card. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>identityCard: Resident identity card.</description></item>
        /// <item><description>passport: Passport.</description></item>
        /// <item><description>homeReturnPermit: Mainland Travel Permit for Hong Kong and Macao Residents.</description></item>
        /// <item><description>TaiwanCompatriotPermit: Mainland Travel Permit for Taiwan Residents.</description></item>
        /// <item><description>residencePermit: Residence Permit for Hong Kong, Macao, and Taiwan Residents.</description></item>
        /// <item><description>other: Other.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>identityCard</para>
        /// </summary>
        [NameInMap("LegalPersonIDCardType")]
        [Validation(Required=false)]
        public string LegalPersonIDCardType { get; set; }

        /// <summary>
        /// <para>The back-side photo of the legal representative&quot;s ID card (the side with the portrait). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Enter the file path parameter of the file uploaded to OSS. The name of the file to be uploaded cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects</a>.</para>
        /// <remarks>
        /// <para>The system verifies the information based on the legal person&quot;s name and ID card number you entered. If the verification fails, you must upload the photo of the legal representative&quot;s ID card.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("LegalPersonIdCardBackSide")]
        [Validation(Required=false)]
        public string LegalPersonIdCardBackSide { get; set; }

        /// <summary>
        /// <para>The validity period of the legal representative&quot;s ID card. Format: YYYY-MM-DD~YYYY-MM-DD.</para>
        /// <remarks>
        /// <para>If the ID card has a long-term validity period, you can enter 2099-12-31 as the end date.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01~2033-01-01</para>
        /// </summary>
        [NameInMap("LegalPersonIdCardEffTime")]
        [Validation(Required=false)]
        public string LegalPersonIdCardEffTime { get; set; }

        /// <summary>
        /// <para>The front-side photo of the legal representative&quot;s ID card (the side with the national emblem). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Enter the file path parameter of the file uploaded to OSS. The name of the file to be uploaded cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects</a>.</para>
        /// <remarks>
        /// <para>The system verifies the information based on the legal person&quot;s name and ID card number you entered. If the verification fails, you must upload the photo of the legal representative&quot;s ID card.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("LegalPersonIdCardFrontSide")]
        [Validation(Required=false)]
        public string LegalPersonIdCardFrontSide { get; set; }

        /// <summary>
        /// <para>The name of the legal representative. The length cannot exceed 50 characters.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the organization certificate does not contain information about the legal representative but contains information about the person in charge or chief representative, prepare the ID card photo of the corresponding person in charge or chief representative on the certificate.</description></item>
        /// <item><description>If the organization certificate does not contain information about the legal representative or any person in charge, prepare the name and ID card photo of the main person in charge of the business.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Li Hua</para>
        /// </summary>
        [NameInMap("LegalPersonName")]
        [Validation(Required=false)]
        public string LegalPersonName { get; set; }

        /// <summary>
        /// <para>The unified social credit code. The length cannot exceed 150 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>910X********0012</para>
        /// </summary>
        [NameInMap("OrganizationCode")]
        [Validation(Required=false)]
        public string OrganizationCode { get; set; }

        /// <summary>
        /// <para>Additional materials. If you have other certificates, remark materials, or photos, you can upload them here.</para>
        /// </summary>
        [NameInMap("OtherFiles")]
        [Validation(Required=false)]
        public List<SubmitSmsQualificationRequestOtherFiles> OtherFiles { get; set; }
        public class SubmitSmsQualificationRequestOtherFiles : TeaModel {
            /// <summary>
            /// <para>The additional material file. Only PNG, JPG, JPEG, DOC, DOCX, and PDF formats are supported. The file size cannot exceed 5 MB. Enter the file path parameter of the file uploaded to OSS. The name of the file to be uploaded cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456/111.png</para>
            /// </summary>
            [NameInMap("LicensePic")]
            [Validation(Required=false)]
            public string LicensePic { get; set; }

        }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The name of the qualification. It is used to manage and distinguish multiple qualifications you apply for and does not appear in SMS content. The name cannot be the same as an existing qualification name. It supports only Chinese characters, English letters, or a combination of letters and digits. Symbols and pure digits are not supported. The length cannot exceed 100 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Communications Co., Ltd. qualification Li Hua</para>
        /// </summary>
        [NameInMap("QualificationName")]
        [Validation(Required=false)]
        public string QualificationName { get; set; }

        /// <summary>
        /// <para>The remarks. If you have other information to explain or need to leave notes for the qualification verification personnel, you can add a description here.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The purpose of the qualification application. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: <b>Self-use</b>. The entity to which the signature belongs is the same as the entity that has completed the real-name verification for this account.</description></item>
        /// <item><description><b>false</b>: <b>Third-party use</b>. The entity to which the signature belongs is different from the entity that has completed the real-name verification for this account.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UseBySelf")]
        [Validation(Required=false)]
        public bool? UseBySelf { get; set; }

        /// <summary>
        /// <para>Qualification authorization. Specifies whether you agree to share qualifications with other Cloud Communications products (such as domestic voice and domestic number privacy protection). Qualifications can be shared and reused only when you apply for a <b>self-use qualification</b> and the qualification information <b>is consistent with the enterprise information verified for the current Alibaba Cloud account</b>. It is invalid in other cases. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Agree. Your qualification information can be invoked during the qualification verification phase of other Cloud Communications products, exempting you from repeated verification.</description></item>
        /// <item><description>false: Disagree.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WhetherShare")]
        [Validation(Required=false)]
        public bool? WhetherShare { get; set; }

    }

}
