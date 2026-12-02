// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class ModifySmsSignRequest : TeaModel {
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The description of the SMS signature application. The description cannot exceed 200 characters in length.</para>
        /// <para>This description provides reference information for the signature review. A comprehensive application description helps reviewers understand your business scenarios and improves review efficiency. Guidelines:</para>
        /// <list type="bullet">
        /// <item><description>You can provide the usage scenarios of your launched business.</description></item>
        /// <item><description>You can provide SMS message examples in real scenarios to demonstrate your business scenarios.</description></item>
        /// <item><description>You can provide the parameter values of variables to describe the business usage scenarios in detail and explain the reasons for choosing the variable attributes.</description></item>
        /// <item><description>You can provide the website URL of your actual business, the filed domain name address, the download URL in the app marketplace, and more.</description></item>
        /// <item><description>For logon scenarios, you can provide a test account and password.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The current SMS signature is used for Double 11 shopping festival promotion and marketing</para>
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
        public List<ModifySmsSignRequestSignFileList> SignFileList { get; set; }
        public class ModifySmsSignRequestSignFileList : TeaModel {
            /// <summary>
            /// <para>The string of character data obtained after Base64 encoding of the plaintext certificate file for the signature. The image size cannot exceed 2 MB.</para>
            /// <para>In some scenarios, you must upload a certificate file when you apply for a signature. For more information, see <a href="https://help.aliyun.com/document_detail/108076.html">SMS signature specifications</a>.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>R0lGODlhHAAmAKIHAKqqqsvLy0hISObm5vf394uLiwAA</para>
            /// </summary>
            [NameInMap("FileContents")]
            [Validation(Required=false)]
            public string FileContents { get; set; }

            /// <summary>
            /// <para>The format of the supporting documents for the signature. You can upload multiple images. Supported image formats include JPG, PNG, GIF, and JPEG.</para>
            /// <para>In some scenarios, you must upload supporting documents when applying for a signature. For more information, see <a href="https://help.aliyun.com/document_detail/108076.html">SMS signature specifications</a>.</para>
            /// <remarks>
            /// <para>If the signature is intended for use by third parties, or if the source of a signature for personal use by an individually authenticated user is an enterprise or institution name, you must also upload supporting documents and a letter of authorization. For more information, see <a href="https://help.aliyun.com/document_detail/108076.html">Supporting documents</a> and <a href="https://help.aliyun.com/document_detail/56741.html">Letter of authorization</a>.</para>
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
        /// <para>The name of the signature.</para>
        /// <remarks>
        /// <para>You can modify approved signatures, but you cannot modify the signature name. A modified signature must pass the review again before it can be used. Before the review of the modified signature is complete, the original signature cannot be used normally.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The source of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: the full name or abbreviation of an enterprise or institution</description></item>
        /// <item><description><b>1</b>: the full name or abbreviation of a website that has an ICP filing from the MIIT</description></item>
        /// <item><description><b>2</b>: the full name or abbreviation of an app</description></item>
        /// <item><description><b>3</b>: the full name or abbreviation of a WeChat official account or mini program</description></item>
        /// <item><description><b>4</b>: the full name or abbreviation of an e-commerce platform store name</description></item>
        /// <item><description><b>5</b>: the full name or abbreviation of a trademark name</description></item>
        /// </list>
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
        /// <item><description><para><b>0</b>: verification code</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: general</para>
        /// </description></item>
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
