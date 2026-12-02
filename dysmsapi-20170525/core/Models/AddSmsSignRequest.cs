// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class AddSmsSignRequest : TeaModel {
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The description of the SMS signature scenario. The description can be up to 200 characters in length.</para>
        /// <para>The description serves as reference information for signature review. A complete description helps reviewers understand your business scenario and improves review efficiency. Guidelines:</para>
        /// <list type="bullet">
        /// <item><description><para>Provide the use scenario of your launched business.</para>
        /// </description></item>
        /// <item><description><para>Provide real-scenario SMS examples that reflect your business scenario.</para>
        /// </description></item>
        /// <item><description><para>Provide the content of variable parameters and describe the business scenario and the reason for selecting the variable attribute in detail.</para>
        /// </description></item>
        /// <item><description><para>Provide the website link of your actual business, filed domain name address, or app marketplace download link.</para>
        /// </description></item>
        /// <item><description><para>For logon scenarios, provide a test account and password.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The current SMS signature is used for Double 11 promotional marketing.</para>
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
        /// <para>The list of signature files.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("SignFileList")]
        [Validation(Required=false)]
        public List<AddSmsSignRequestSignFileList> SignFileList { get; set; }
        public class AddSmsSignRequestSignFileList : TeaModel {
            /// <summary>
            /// <para>The Base64-encoded string of the qualification certificate file for the signature. The image cannot exceed 2 MB. In some scenarios, you must upload a certificate file when applying for a signature.</para>
            /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/463316.html">File upload specifications</a>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>R0lGODlhHAAmAKIHAKqqqsvLy0hISObm5vf394uL****</para>
            /// </summary>
            [NameInMap("FileContents")]
            [Validation(Required=false)]
            public string FileContents { get; set; }

            /// <summary>
            /// <para>The format of the certificate file for the signature. You can upload multiple images. Supported plaintext formats are JPG, PNG, GIF, and JPEG. In some scenarios, you must upload a certificate file when applying for a signature.</para>
            /// <remarks>
            /// <para>If the signature is used by others or the signature source of a user who has completed verify your identity - Individual account is an enterprise or public institution name, you must also upload a certificate file and a delegate authorization letter. For details, see <a href="https://help.aliyun.com/document_detail/108076.html">Certificate files</a> and <a href="https://help.aliyun.com/document_detail/56741.html">Letter of authorization</a>.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jpg</para>
            /// </summary>
            [NameInMap("FileSuffix")]
            [Validation(Required=false)]
            public string FileSuffix { get; set; }

        }

        /// <summary>
        /// <para>The signature name. The signature name must comply with the <a href="~~108076#section-0p8-qn8-mmy~~">signature specifications</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Signature names are case-insensitive. For example, <b>Aliyun Communication</b> and <b>aliyun communication</b> are considered the same name.</description></item>
        /// <item><description>If your verification code signature and general-purpose signature have the same name, the system uses the general-purpose signature to send messages by default.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>China Chinese Chinese.</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The source of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: the full name or abbreviation of an enterprise or public institution.</description></item>
        /// <item><description><b>1</b>: the full name or abbreviation of a website that has an Chinese Chinese Chinese Chinese filing.</description></item>
        /// <item><description><b>2</b>: the full name or abbreviation of an app.</description></item>
        /// <item><description><b>3</b>: the full name or abbreviation of an official account or mini program.</description></item>
        /// <item><description><b>4</b>: the full name or abbreviation of an e-commerce store.</description></item>
        /// <item><description><b>5</b>: the full name or abbreviation of a trademark.</description></item>
        /// </list>
        /// <para>For more information about signature sources, see <a href="https://www.alibabacloud.com/help/en/sms/user-guide/signature-specifications-1#section-xup-k46-yi4">Signature sources</a>.</para>
        /// <remarks>
        /// <para>This operation does not support applying for signatures whose source is <b>Testing or Learning</b> or <b>Online Trial</b>. To apply for signatures with these sources, go to the <a href="https://dysms.console.aliyun.com/domestic/text/sign/add/qualification">China Chinese Chinese console</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SignSource")]
        [Validation(Required=false)]
        public int? SignSource { get; set; }

        /// <summary>
        /// <para>The type of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: verification code</description></item>
        /// <item><description><b>1</b>: general-purpose</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SignType")]
        [Validation(Required=false)]
        public int? SignType { get; set; }

    }

}
