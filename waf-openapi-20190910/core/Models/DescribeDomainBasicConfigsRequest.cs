// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeDomainBasicConfigsRequest : TeaModel {
        /// <summary>
        /// <para>The access mode of the domain name. This parameter is used to query domain configurations that are added to WAF for protection by using the specified access mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>waf-cloud-dns</b>: CNAME access.</description></item>
        /// <item><description><b>waf-cloud-native</b>: transparent access.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, all domain configurations are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cloud-dns</para>
        /// </summary>
        [NameInMap("AccessType")]
        [Validation(Required=false)]
        public string AccessType { get; set; }

        /// <summary>
        /// <para>The origin server type. This parameter is used to query domain configurations that are added to WAF for protection in transparent access mode by using the specified origin server type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: ECS instance.</description></item>
        /// <item><description><b>1</b>: CLB instance.</description></item>
        /// <item><description><b>2</b>: ALB instance.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, all domain configurations are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("CloudNativeProductId")]
        [Validation(Required=false)]
        public int? CloudNativeProductId { get; set; }

        /// <summary>
        /// <para>The keyword of the domain name. This parameter is used to query domain configurations that contain the specified keyword.</para>
        /// <para>If you do not specify this parameter, all domain configurations are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyundoc</para>
        /// </summary>
        [NameInMap("DomainKey")]
        [Validation(Required=false)]
        public string DomainKey { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> operation to query the ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-tl32ast****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The page number for a paging query. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page for a paging query. Default value: <b>10</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the website domain belongs in Resource Management.</para>
        /// <para>If you do not specify this parameter, the default resource group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm2pz25js****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
