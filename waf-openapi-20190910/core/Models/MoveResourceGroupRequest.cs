// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class MoveResourceGroupRequest : TeaModel {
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
        /// <para>The ID of the resource group to which you want to move the WAF resource.</para>
        /// <para>After you create a resource group in Resource Management, a unique identifier is generated for the resource group, which is the resource group ID (ResourceGroupId).</para>
        /// <para>You can view all resource group IDs on the <b>Resource Group</b> page in the <a href="https://resourcemanager.console.aliyun.com/resource-groups">Resource Management console</a>, or call the <a href="https://help.aliyun.com/document_detail/158855.html">ListResourceGroups</a> operation provided by Resource Management to query all resource group IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-atstuj3rtop****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the WAF resource to move.</para>
        /// <para>After you configure a Website Config for a domain name in WAF, the domain name represents a WAF resource. A WAF resource uses a resource ID (ResourceId) as its unique identity in Resource Management. The resource ID of a WAF resource is in the format of <c>&lt;InstanceId&gt;~&lt;Domain&gt;</c>:</para>
        /// <list type="bullet">
        /// <item><description><para><c>&lt;InstanceId&gt;</c> specifies the ID of the current WAF instance. You can invoke the <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> operation in the WAF API to query the ID of the current WAF instance.</para>
        /// </description></item>
        /// <item><description><para><c>&lt;Domain&gt;</c> specifies the website domain name that is added to the WAF instance for protection. You can invoke the <a href="https://help.aliyun.com/document_detail/255880.html">DescribeDomainList</a> operation in the WAF API to query all domain names added to the WAF instance for protection.</para>
        /// </description></item>
        /// <item><description><para><c>&lt;InstanceId&gt;</c> and <c>&lt;Domain&gt;</c> are connected by <c>~</c> to form the resource ID of the WAF domain name resource.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-09k1rd5****~<a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The type of the WAF resource. Set the value to <b>domain</b>, which indicates that the WAF resource type is domain name only.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>domain</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
