// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateCaasmAssetStatusRequest : TeaModel {
        /// <summary>
        /// <para>The name of the business system to which the asset belongs. This parameter takes effect only for domain names (Category=0). Maximum length: 256 characters. If you do not specify this parameter, the value is not modified. If you specify an empty string, the value is cleared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E-commerce business system</para>
        /// </summary>
        [NameInMap("BusinessSystem")]
        [Validation(Required=false)]
        public string BusinessSystem { get; set; }

        /// <summary>
        /// <para>The asset category. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: domain name.</description></item>
        /// <item><description><b>1</b>: IP address.</description></item>
        /// <item><description><b>2</b>: certificate.
        /// If you specify other values, an invalid parameter error is returned.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public int? Category { get; set; }

        /// <summary>
        /// <para>The filter condition. The value is a JSON array string in the format of [{&quot;name&quot;:&quot;filter key&quot;,&quot;logicalExp&quot;:&quot;AND or OR&quot;,&quot;value&quot;:&quot;filter value&quot;}]. Filter keys include rootDomain, subDomain, relatedIp, ip, port, status, license, createTime, expireTime, and tagIdList. The default value of logicalExp is OR. An empty array <b>[]</b> indicates that all matching assets of the current tenant are selected. This parameter is ignored if IdList is specified. Batch status changes filtered by tag (tagIdList) are not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

        /// <summary>
        /// <para>The description of the exclusion reason. This parameter takes effect only for domain names (Category=0) and is required when you set the asset to an excluded status such as IGNORED or NOT_OWNED. Maximum length: 256 characters. If you do not specify this parameter, the value is not modified. If you specify an empty string, the value is cleared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Third-party hosted domain name, not owned by the company</para>
        /// </summary>
        [NameInMap("ExclusionReason")]
        [Validation(Required=false)]
        public string ExclusionReason { get; set; }

        /// <summary>
        /// <para>Specifies whether to handle associated assets in a coordinated manner. Default value: false. Domain names are handled along with their associated IP addresses. IP addresses are handled along with their associated domain names. Certificates are handled along with their associated domain names. Coordinated handling is not performed for domain names whose Status is IGNORED or NOT_OWNED. If RelatedIpAssetIdList is explicitly specified, the coordinated handling is performed based on the exact selection.</para>
        /// </summary>
        [NameInMap("HandleRelated")]
        [Validation(Required=false)]
        public bool? HandleRelated { get; set; }

        /// <summary>
        /// <para>The list of asset record IDs to be processed. A maximum of 100 IDs are supported. If IdList is specified, the Criteria filter condition is ignored. If IdList is not specified, assets are selected based on Criteria. Batch processing automatically skips assets from cloud synchronization sources.</para>
        /// </summary>
        [NameInMap("IdList")]
        [Validation(Required=false)]
        public List<long?> IdList { get; set; }

        /// <summary>
        /// <para>The language of the asset profile report that is asynchronously generated after the ownership is submitted. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.
        /// If you do not specify this parameter, the user&quot;s preferred language is used.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the department to which the asset belongs. This parameter takes effect only for domain names (Category=0). Maximum length: 256 characters. If you do not specify this parameter, the value is not modified. If you specify an empty string, the value is cleared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Security O&amp;M Department</para>
        /// </summary>
        [NameInMap("OwnerDepartment")]
        [Validation(Required=false)]
        public string OwnerDepartment { get; set; }

        /// <summary>
        /// <para>The list of associated IP asset IDs whose ownership needs to be synchronously updated. A maximum of 100 IDs are supported. This parameter is supported only for single domain name operations. You must specify Status and exactly one domain name in IdList. You can only select IP assets that are directly resolved from the domain name. An empty array indicates that no associated assets are synchronously processed. If you do not specify this parameter and HandleRelated is set to true, all recommended IP addresses are synchronously processed.</para>
        /// </summary>
        [NameInMap("RelatedIpAssetIdList")]
        [Validation(Required=false)]
        public List<long?> RelatedIpAssetIdList { get; set; }

        /// <summary>
        /// <para>The target asset status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ASSIGNED</b>: assigned. The Attack Surface Management feature must be enabled. Otherwise, an unsupported operation error is returned.</description></item>
        /// <item><description><b>UNCONFIRMED</b>: unconfirmed.</description></item>
        /// <item><description><b>UNDER_INVESTIGATION</b>: under investigation.</description></item>
        /// <item><description><b>IGNORED</b>: ignored.</description></item>
        /// <item><description><b>NOT_OWNED</b>: not owned by the company. This value is supported only for domain names (Category=0).
        /// When the status is IGNORED or NOT_OWNED, the ownership of associated IP addresses is not synchronously modified. For domain names, you can leave Status empty to update only the ownership information.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASSIGNED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
