// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class UpdateSmsQualificationRequest : TeaModel {
        /// <summary>
        /// <para>The validity period of the administrator&quot;s ID card. Format: YYYY-MM-DD~YYYY-MM-DD.</para>
        /// <remarks>
        /// <para>If the ID card has a long-term validity period, you can set the end date to 2099-12-31.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01~2033-01-01</para>
        /// </summary>
        [NameInMap("AdminIDCardExpDate")]
        [Validation(Required=false)]
        public string AdminIDCardExpDate { get; set; }

        /// <summary>
        /// <para>The front photo of the administrator&quot;s ID card (the side with the national emblem). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Specify the file path of the image uploaded to OSS. The file name cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects to OSS</a>.</para>
        /// <remarks>
        /// <para>Notice: 
        /// Color originals of the certificate do not require a seal. If you upload a photocopy or a black-and-white photo, you must affix the official red seal of the enterprise on the photocopy and upload a photo of it.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("AdminIDCardFrontFace")]
        [Validation(Required=false)]
        public string AdminIDCardFrontFace { get; set; }

        /// <summary>
        /// <para>The ID card number of the administrator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>511391********5123</para>
        /// </summary>
        [NameInMap("AdminIDCardNo")]
        [Validation(Required=false)]
        public string AdminIDCardNo { get; set; }

        /// <summary>
        /// <para>The back photo of the administrator&quot;s ID card (the side with the portrait). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Specify the file path of the image uploaded to OSS. The file name cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects to OSS</a>.</para>
        /// <remarks>
        /// <para>Notice: 
        /// Color originals of the certificate do not require a seal. If you upload a photocopy or a black-and-white photo, you must affix the official red seal of the enterprise on the photocopy and upload a photo of it.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("AdminIDCardPic")]
        [Validation(Required=false)]
        public string AdminIDCardPic { get; set; }

        /// <summary>
        /// <para>The ID card type of the administrator. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>identityCard: Resident identity card.</description></item>
        /// <item><description>passport: Passport.</description></item>
        /// <item><description>homeReturnPermit: Mainland Travel Permit for Hong Kong and Macao Residents.</description></item>
        /// <item><description>TaiwanCompatriotPermit: Mainland Travel Permit for Taiwan Residents.</description></item>
        /// <item><description>residencePermit: Residence Permit for Hong Kong, Macao, and Taiwan Residents.</description></item>
        /// <item><description>other: Other.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>identityCard</para>
        /// </summary>
        [NameInMap("AdminIDCardType")]
        [Validation(Required=false)]
        public string AdminIDCardType { get; set; }

        /// <summary>
        /// <para>The name of the administrator.</para>
        /// <remarks>
        /// <para>The administrator (also known as the handler) refers to the person who logs on to the Alibaba Cloud account and manages the SMS business. This is typically the operations personnel who manages the qualifications, signatures, and templates under the Alibaba Cloud account, sends SMS messages, and can receive verification codes on their mobile phone. The administrator is not necessarily the account administrator of the Alibaba Cloud account, and the administrator can be the same person as the legal representative of the enterprise.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Li Hua</para>
        /// </summary>
        [NameInMap("AdminName")]
        [Validation(Required=false)]
        public string AdminName { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the administrator. Format: a mobile phone number with the +, +86, 0086, or 86 prefix, or without any prefix, such as 1390000****.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>137********</para>
        /// </summary>
        [NameInMap("AdminPhoneNo")]
        [Validation(Required=false)]
        public string AdminPhoneNo { get; set; }

        /// <summary>
        /// <para>The enterprise business certificate information. This parameter is required when the purpose of the qualification to be modified is for third-party use.</para>
        /// </summary>
        [NameInMap("BusinessLicensePics")]
        [Validation(Required=false)]
        public List<UpdateSmsQualificationRequestBusinessLicensePics> BusinessLicensePics { get; set; }
        public class UpdateSmsQualificationRequestBusinessLicensePics : TeaModel {
            /// <summary>
            /// <para>The business certificate image. Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Specify the file path of the image uploaded to OSS. The file name cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects to OSS</a>.</para>
            /// <remarks>
            /// <para>Notice: 
            /// Color originals of the certificate do not require a seal. If you upload a photocopy or a black-and-white photo, you must affix the official red seal of the enterprise on the photocopy and upload a photo of it.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>123456/111.png</para>
            /// </summary>
            [NameInMap("LicensePic")]
            [Validation(Required=false)]
            public string LicensePic { get; set; }

            /// <summary>
            /// <para>The business certificate type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>socialCreditLicense: Social credit code certificate.</description></item>
            /// <item><description>businessLicense: Enterprise business license.</description></item>
            /// <item><description>signLegalLicense: Legal person certificate of a public institution.</description></item>
            /// <item><description>otherLicense: Other.</description></item>
            /// </list>
            /// <para>Upload one of the preceding certificates. The certificate must contain the enterprise name, unified social credit code, and certificate validity period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>businessLicense</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The validity period of the business certificate. Format: YYYY-MM-DD~YYYY-MM-DD.</para>
        /// <remarks>
        /// <para>If the certificate has a long-term validity period, you can set the end date to 2099-12-31.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01~2033-01-01</para>
        /// </summary>
        [NameInMap("BussinessLicenseExpDate")]
        [Validation(Required=false)]
        public string BussinessLicenseExpDate { get; set; }

        /// <summary>
        /// <para>The mobile phone verification code. Call the <a href="~~RequiredPhoneCode~~">RequiredPhoneCode</a> operation and pass in the <b>administrator mobile phone number</b>, and then enter the received SMS verification code here.</para>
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
        /// <para>The enterprise name. Supported symbols include the middle dot (·), Chinese brackets (【】 and （）), English parentheses (()), and spaces. The name cannot contain other symbols or consist only of digits. The maximum length is 150 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Communications Co., Ltd</para>
        /// </summary>
        [NameInMap("CompanyName")]
        [Validation(Required=false)]
        public string CompanyName { get; set; }

        /// <summary>
        /// <para>The ID card number of the legal representative.</para>
        /// 
        /// <b>Example:</b>
        /// <para>511391********5123</para>
        /// </summary>
        [NameInMap("LegalPersonIDCardNo")]
        [Validation(Required=false)]
        public string LegalPersonIDCardNo { get; set; }

        /// <summary>
        /// <para>The ID card type of the legal representative. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>identityCard: Resident identity card.</description></item>
        /// <item><description>passport: Passport.</description></item>
        /// <item><description>homeReturnPermit: Mainland Travel Permit for Hong Kong and Macao Residents.</description></item>
        /// <item><description>TaiwanCompatriotPermit: Mainland Travel Permit for Taiwan Residents.</description></item>
        /// <item><description>residencePermit: Residence Permit for Hong Kong, Macao, and Taiwan Residents.</description></item>
        /// <item><description>other: Other.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>identityCard</para>
        /// </summary>
        [NameInMap("LegalPersonIDCardType")]
        [Validation(Required=false)]
        public string LegalPersonIDCardType { get; set; }

        /// <summary>
        /// <para>The back photo of the legal representative&quot;s ID card (the side with the portrait). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Specify the file path of the image uploaded to OSS. The file name cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects to OSS</a>.</para>
        /// <remarks>
        /// <para>The system verifies the information based on the legal representative&quot;s name and ID card number that you provide. If the verification fails, you must upload the photo of the legal representative&quot;s ID card.</para>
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
        /// <para>If the ID card has a long-term validity period, you can set the end date to 2099-12-31.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01~2033-01-01</para>
        /// </summary>
        [NameInMap("LegalPersonIdCardEffTime")]
        [Validation(Required=false)]
        public string LegalPersonIdCardEffTime { get; set; }

        /// <summary>
        /// <para>The front photo of the legal representative&quot;s ID card (the side with the national emblem). Only JPG, PNG, GIF, and JPEG formats are supported. The image size cannot exceed 5 MB. Specify the file path of the image uploaded to OSS. The file name cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects to OSS</a>.</para>
        /// <remarks>
        /// <para>The system verifies the information based on the legal representative&quot;s name and ID card number that you provide. If the verification fails, you must upload the photo of the legal representative&quot;s ID card.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123456/111.png</para>
        /// </summary>
        [NameInMap("LegalPersonIdCardFrontSide")]
        [Validation(Required=false)]
        public string LegalPersonIdCardFrontSide { get; set; }

        /// <summary>
        /// <para>The name of the legal representative.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the organization certificate does not contain information about the legal representative but contains information about the person in charge or chief representative, prepare the ID card photo of the corresponding person in charge or chief representative on the certificate.</description></item>
        /// <item><description>If the organization certificate does not contain information about the legal representative or any person in charge, prepare the name and ID card photo of the primary person in charge of the business.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Li Hua</para>
        /// </summary>
        [NameInMap("LegalPersonName")]
        [Validation(Required=false)]
        public string LegalPersonName { get; set; }

        /// <summary>
        /// <para>The review order ID. You can obtain the qualifications and their corresponding review order IDs under the current account by <a href="~~QuerySmsQualificationRecord~~">querying the qualification list</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2001*****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>The additional materials. If you have other supporting documents, remark materials, or photos, you can upload them here.</para>
        /// </summary>
        [NameInMap("OtherFiles")]
        [Validation(Required=false)]
        public List<UpdateSmsQualificationRequestOtherFiles> OtherFiles { get; set; }
        public class UpdateSmsQualificationRequestOtherFiles : TeaModel {
            /// <summary>
            /// <para>The additional material file. Only PNG, JPG, JPEG, DOC, DOCX, and PDF formats are supported. The file size cannot exceed 5 MB. Specify the file path of the file uploaded to OSS. The file name cannot contain Chinese characters or special characters. For more information about the upload operation, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload objects to OSS</a>.</para>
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
        /// <para>The qualification ID, which is the ID returned when you <a href="~~SubmitSmsQualification~~">apply for an SMS qualification</a>. You can obtain the qualification IDs under the current account by <a href="~~QuerySmsQualificationRecord~~">querying the qualification list</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000****</para>
        /// </summary>
        [NameInMap("QualificationGroupId")]
        [Validation(Required=false)]
        public long? QualificationGroupId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
