// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class CreateVerifySchemeRequest : TeaModel {
        /// <summary>
        /// <para>The name of the app.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Communication</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The authentication type. By default, this parameter is left empty. You can specify multiple values separated by commas (,) only when phone number authentication is supported. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>1</b>: Phone number authentication.</para>
        /// </description></item>
        /// <item><description><para><b>2</b>: SMS authentication.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1,2</para>
        /// </summary>
        [NameInMap("AuthType")]
        [Validation(Required=false)]
        public string AuthType { get; set; }

        /// <summary>
        /// <para>The bundle ID. This parameter is required when OsType is set to iOS. The value must be 1 to 128 characters in length and can contain digits, letters, hyphens (-), underscores (_), and periods (.).</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.aliyundoc.com</para>
        /// </summary>
        [NameInMap("BundleId")]
        [Validation(Required=false)]
        public string BundleId { get; set; }

        /// <summary>
        /// <para>The code for the China Mobile channel. By default, this parameter is left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CmApiCode")]
        [Validation(Required=false)]
        public long? CmApiCode { get; set; }

        /// <summary>
        /// <para>The code for the China Telecom channel. By default, this parameter is left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("CtApiCode")]
        [Validation(Required=false)]
        public long? CtApiCode { get; set; }

        /// <summary>
        /// <para>The code for the China Unicom channel. By default, this parameter is left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CuApiCode")]
        [Validation(Required=false)]
        public long? CuApiCode { get; set; }

        /// <summary>
        /// <para>The email address used to receive the key. By default, this parameter is left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@aliyundoc.com">username@aliyundoc.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The app ID. This parameter is required when OsType is set to <c>Harmony</c>. The value must be a 19-digit number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>57658*********34905</para>
        /// </summary>
        [NameInMap("HmAppIdentifier")]
        [Validation(Required=false)]
        public string HmAppIdentifier { get; set; }

        /// <summary>
        /// <para>The package name. This parameter is required when OsType is set to <c>Harmony</c>. The value must be 7 to 127 characters in length, start with a letter, and can contain digits, letters, underscores (_), and periods (.).</para>
        /// 
        /// <b>Example:</b>
        /// <para>com.aliyun.harmonydemo</para>
        /// </summary>
        [NameInMap("HmPackageName")]
        [Validation(Required=false)]
        public string HmPackageName { get; set; }

        /// <summary>
        /// <para>The package signature. This parameter is required when OsType is set to <c>Harmony</c>. The value must be 64 characters in length and can contain digits and letters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>65C0B**********D4E80A135636F9A17AFFB540E4E9D2520DC095B68120EA812</para>
        /// </summary>
        [NameInMap("HmSignName")]
        [Validation(Required=false)]
        public string HmSignName { get; set; }

        /// <summary>
        /// <para>The IP address whitelist. By default, this parameter is left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>139.9.xx.xx
        /// 122.112.xx.xx
        /// 139.9.xx.xx/24</para>
        /// </summary>
        [NameInMap("IpWhiteList")]
        [Validation(Required=false)]
        public string IpWhiteList { get; set; }

        /// <summary>
        /// <para>The origin address of the H5 scheme page. We recommend that you specify a domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://h5.minexiot.com">https://h5.minexiot.com</a></para>
        /// </summary>
        [NameInMap("Origin")]
        [Validation(Required=false)]
        public string Origin { get; set; }

        /// <summary>
        /// <para>The type of the terminal operating system. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>iOS</description></item>
        /// <item><description>Android</description></item>
        /// <item><description>Harmony</description></item>
        /// <item><description>Web</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>iOS</para>
        /// </summary>
        [NameInMap("OsType")]
        [Validation(Required=false)]
        public string OsType { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The package name. This parameter is required when OsType is set to Android. The value must be 1 to 128 characters in length and can contain digits, letters, hyphens (-), underscores (_), and periods (.).</para>
        /// 
        /// <b>Example:</b>
        /// <para>com.aliyun</para>
        /// </summary>
        [NameInMap("PackName")]
        [Validation(Required=false)]
        public string PackName { get; set; }

        /// <summary>
        /// <para>The package signature. This parameter is required when OsType is set to Android. The value must be 32 characters in length and can contain digits and letters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecf65**********8ea68eda4c4a084cb</para>
        /// </summary>
        [NameInMap("PackSign")]
        [Validation(Required=false)]
        public string PackSign { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The scheme type. By default, this parameter is left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("SceneType")]
        [Validation(Required=false)]
        public string SceneType { get; set; }

        /// <summary>
        /// <para>The name of the scheme.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>One-tap logon authentication scheme</para>
        /// </summary>
        [NameInMap("SchemeName")]
        [Validation(Required=false)]
        public string SchemeName { get; set; }

        /// <summary>
        /// <para>The bound SMS signature. This parameter takes effect only when AuthType includes 2 (SMS authentication). The signature must be created under the Phone Number Authentication product and approved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud SMS test dedicated</para>
        /// </summary>
        [NameInMap("SmsSignName")]
        [Validation(Required=false)]
        public string SmsSignName { get; set; }

        /// <summary>
        /// <para>The URL of the page used for the H5 scheme.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://h5.minexiot.com/">https://h5.minexiot.com/</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public string Url { get; set; }

    }

}
