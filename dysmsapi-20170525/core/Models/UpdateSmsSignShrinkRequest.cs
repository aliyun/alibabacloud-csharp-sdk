// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class UpdateSmsSignShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the app ICP filing entity.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If SignSource is set to 2, you must pass the ICP filing entity ID.</description></item>
        /// <item><description>You can obtain the ICP filing entity ID by calling the <a href="~~CreateSmsAppIcpRecord~~">CreateSmsAppIcpRecord</a> API operation.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>100001***1234</para>
        /// </summary>
        [NameInMap("AppIcpRecordId")]
        [Validation(Required=false)]
        public long? AppIcpRecordId { get; set; }

        /// <summary>
        /// <para>The app store link. If the signature source is &quot;Launched App&quot;, which means the SignSource parameter is set to 2, enter an app store link that starts with http:// or https:// and make sure that the app is launched.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com/">http://www.aliyun.com/</a></para>
        /// </summary>
        [NameInMap("ApplySceneContent")]
        [Validation(Required=false)]
        public string ApplySceneContent { get; set; }

        /// <summary>
        /// <para>The ID of the letter of authorization. If the signature is for third-party use, the ID of the letter of authorization cannot be empty. Otherwise, the signature review fails. The unified social credit code in the letter of authorization must be consistent with the unified social credit code field in the qualification information bound to the signature. Otherwise, the signature creation fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000********1234</para>
        /// </summary>
        [NameInMap("AuthorizationLetterId")]
        [Validation(Required=false)]
        public long? AuthorizationLetterId { get; set; }

        /// <summary>
        /// <para>The additional materials. Upload supplementary business proof documents or business screenshots to help reviewers understand your business details. For more information, see <a href="~~108076#section-xup-k46-yi4~~">Signature application materials</a> and upload the relevant materials.</para>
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
        /// <item><description>Before applying for an SMS signature, <a href="https://www.alibabacloud.com/help/en/sms/user-guide/new-qualification">apply for a qualification</a>.</description></item>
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
        /// <para>The scenario description of the SMS signature. This is one of the reference information for signature review. The length cannot exceed 200 characters.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can provide the usage scenarios of launched services and provide website links or app store download links for the actual services.</description></item>
        /// <item><description>You can provide a complete SMS example to reflect your business scenarios.</description></item>
        /// <item><description>You can provide the parameter passing content of variables to describe the business usage scenarios and the reasons for selecting the variable attributes in detail.</description></item>
        /// <item><description>If the signature involves government or enterprise institutions, add a remark with the landline phone number of the institution.</description></item>
        /// </list>
        /// </remarks>
        /// <para>A complete application description improves the review efficiency of signatures and templates. If the description is not filled out according to the specifications or is left blank, the signature review may be affected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Apply for a verification code for the logon scenario</para>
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
        /// <para>The SMS signature that has not passed the review. You can view the SMS signatures that failed the review on the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Domestic Message &gt; Signature Management</a> tab in the console. You can also call the <a href="~~QuerySmsSignList~~">QuerySmsSignList</a> API operation to view the SMS signatures that failed the review.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Verification Code</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The signature source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: The full name or abbreviation of an enterprise or institution. <b>(Recommended)</b></description></item>
        /// <item><description><b>5</b>: The full name or abbreviation of a trademark.</description></item>
        /// <item><description><b>2</b>: The full name or abbreviation of an app. <b>(Not recommended)</b></description></item>
        /// </list>
        /// <para>For detailed descriptions of signature sources, see <a href="~~108076#section-fow-bfu-wo9~~">Signature sources</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("SignSource")]
        [Validation(Required=false)]
        public int? SignSource { get; set; }

        /// <summary>
        /// <para>The signature type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Verification code.</description></item>
        /// <item><description><b>1</b>: General (default).</description></item>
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
        /// <para>The signature usage. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false: Self-use (default). The signature is the enterprise, website, or product name that has passed the real-name verification of the current account.</para>
        /// </description></item>
        /// <item><description><para>true: Third-party use. The signature is an enterprise, website, or product name that has not passed the real-name verification of the current account.</para>
        /// <remarks>
        /// <para>Notice: If the signature is for self-use, select a self-use qualification ID. If the signature is for third-party use, select a third-party use qualification ID.</notice></para>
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
        /// <item><description>If SignSource is set to 5, you must pass the trademark entity ID.</description></item>
        /// <item><description>You can obtain the trademark entity ID by calling the <a href="~~CreateSmsTrademark~~">CreateSmsTrademark</a> API operation.</description></item>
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
