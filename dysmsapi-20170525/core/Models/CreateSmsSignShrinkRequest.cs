// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateSmsSignShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the app ICP filing entity.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>When SignSource is 2, the ICP filing entity ID is required.</description></item>
        /// <item><description>You can obtain the ICP filing entity ID by calling the <a href="~~CreateSmsAppIcpRecord~~">Create an ICP filing entity</a> API operation.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10000****029</para>
        /// </summary>
        [NameInMap("AppIcpRecordId")]
        [Validation(Required=false)]
        public long? AppIcpRecordId { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>Notice: Signatures from launched apps are no longer supported.
        /// The app store link. If the signature source is &quot;Launched App&quot;, which means the value of SignSource is 2, enter an app store link starting with http:// or https://, and ensure that the app is launched.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com/">http://www.aliyun.com/</a></para>
        /// </summary>
        [NameInMap("ApplySceneContent")]
        [Validation(Required=false)]
        public string ApplySceneContent { get; set; }

        /// <summary>
        /// <para>The ID of the letter of authorization. When the signature is for third-party use, the letter of authorization ID cannot be empty, otherwise the signature review will fail. The unified social credit code in the letter of authorization must be consistent with the unified social credit code field in the qualification information bound to the signature, otherwise the signature creation fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000********1234</para>
        /// </summary>
        [NameInMap("AuthorizationLetterId")]
        [Validation(Required=false)]
        public long? AuthorizationLetterId { get; set; }

        /// <summary>
        /// <para>Additional materials. Upload supplementary business proof documents or business screenshots to help reviewers understand your business details. For more information, see <a href="~~108076#section-xup-k46-yi4~~">Signature application materials</a> to upload relevant materials.</para>
        /// </summary>
        [NameInMap("MoreData")]
        [Validation(Required=false)]
        public string MoreDataShrink { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the approved qualification.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Before applying for a text message signature, <a href="https://help.aliyun.com/document_detail/2539801.html">apply for a qualification</a> first.</description></item>
        /// <item><description>You can view the qualification ID on the <a href="https://dysms.console.aliyun.com/domestic/text/qualification">Qualification Management</a> page.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8563**</para>
        /// </summary>
        [NameInMap("QualificationId")]
        [Validation(Required=false)]
        public long? QualificationId { get; set; }

        /// <summary>
        /// <para>The scenario description of the text message signature. This is one of the reference information for signature review. The length cannot exceed 200 characters.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can provide the usage scenarios of launched services and provide website links or app store download links of the actual services.</description></item>
        /// <item><description>You can provide a complete text message example to reflect your business scenario.</description></item>
        /// <item><description>You can provide the parameter passing content of variables to describe the business usage scenarios and the reasons for choosing this variable attribute in detail.</description></item>
        /// <item><description>If the signature involves government or enterprise institutions, note the fixed telephone number of the institution.</description></item>
        /// </list>
        /// </remarks>
        /// <para>Complete application descriptions improve the review efficiency of signatures and templates. Failure to fill in or filling in incorrectly according to the specifications may affect the approval of your signature review.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Use verification codes for logon scenarios</para>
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
        /// <para>The name of the signature. The signature name must comply with the <a href="~~108076#section-0p8-qn8-mmy~~">Signature specifications</a>:</para>
        /// <list type="bullet">
        /// <item><description><para>The length is limited to 2 to 18 characters. Words such as &quot;test&quot; are not supported.</para>
        /// </description></item>
        /// <item><description><para>Symbols such as [], (), and [] are not supported. Special characters such as enumeration commas, commas, periods, and spaces are not supported.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The signature name is case-sensitive. For example, [Aliyun Communication] and [aliyun Communication] are considered two different signatures.</description></item>
        /// <item><description>If your verification code signature and general signature have the same name, the system uses the general signature to send text messages by default.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Verification Code</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The source of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: The full name or abbreviation of an enterprise or institution. <b>(Recommended)</b></description></item>
        /// <item><description><b>5</b>: The full name or abbreviation of a trademark.</description></item>
        /// <item><description><b>2</b>: The full name or abbreviation of an app. <b>(Not recommended)</b></description></item>
        /// </list>
        /// <para>For detailed descriptions of signature sources, see <a href="~~108076#section-fow-bfu-wo9~~">Signature sources</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("SignSource")]
        [Validation(Required=false)]
        public int? SignSource { get; set; }

        /// <summary>
        /// <para>The type of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: Verification code.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: General (default).</para>
        /// </description></item>
        /// </list>
        /// <para>Use the default value: <b>General</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SignType")]
        [Validation(Required=false)]
        public int? SignType { get; set; }

        /// <summary>
        /// <para>The purpose of the signature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false: Self-use (default). The signature is the enterprise, website, or product name verified under the current account.</para>
        /// </description></item>
        /// <item><description><para>true: Third-party use. The signature is an enterprise, website, or product name not verified under the current account.</para>
        /// <remarks>
        /// <para>Notice: When the signature is for self-use, select a self-use qualification ID. When the signature is for third-party use, select a third-party qualification ID.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ThirdParty")]
        [Validation(Required=false)]
        public bool? ThirdParty { get; set; }

        /// <summary>
        /// <para>The ID of the trademark entity.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><ol>
        /// <item><description>When SignSource is 5, the trademark entity ID is required.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><ol start="2">
        /// <item><description>You can obtain the trademark entity ID by calling the <a href="~~CreateSmsTrademark~~">Create a trademark entity</a> API operation.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><ol start="3">
        /// <item><description>According to the real-name registration and reporting regulatory requirements of operators, you must transmit the relevant field information. Otherwise, the probability of review failure or operator reporting failure will significantly increase.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1000009081***</para>
        /// </summary>
        [NameInMap("TrademarkId")]
        [Validation(Required=false)]
        public long? TrademarkId { get; set; }

    }

}
