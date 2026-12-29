// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20220616.Models
{
    public class UpdateWhiteRuleListRequest : TeaModel {
        /// <summary>
        /// <para>The alert whitelist rule. Encode the following content as a JSON string.</para>
        /// <list type="bullet">
        /// <item><description>To update an existing rule, set WhiteRuleId to the ID of the existing rule and set Expression to a single expression object. You can use the Expression object returned by DescribeWhiteRuleList and retain the capitalization of fields such as Logic and Conditions.</description></item>
        /// <item><description>To create a rule, set WhiteRuleId to 0 and set Expression to an array of rule objects. The expression field of each rule object contains an expression object.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Logic&quot;:&quot;1&quot;,&quot;Conditions&quot;:[{&quot;ItemId&quot;:1,&quot;Operator&quot;:&quot;=&quot;,&quot;IsNot&quot;:false,&quot;Left&quot;:{&quot;Value&quot;:&quot;ip&quot;,&quot;IsVar&quot;:true},&quot;Right&quot;:{&quot;Value&quot;:&quot;192.0.2.1&quot;,&quot;IsVar&quot;:false,&quot;Type&quot;:&quot;String&quot;}}]}</para>
        /// </summary>
        [NameInMap("Expression")]
        [Validation(Required=false)]
        public string Expression { get; set; }

        /// <summary>
        /// <para>The globally unique ID of the incident.</para>
        /// 
        /// <b>Example:</b>
        /// <para>85ea4241-798f-4684-a876-65d4f0c3****</para>
        /// </summary>
        [NameInMap("IncidentUuid")]
        [Validation(Required=false)]
        public string IncidentUuid { get; set; }

        /// <summary>
        /// <para>The region where the data management center for Threat Analysis is located. Select the region of the management center based on the region where your assets are located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are located in the Chinese mainland and Hong Kong (China).</description></item>
        /// <item><description>ap-southeast-1: Assets are located outside the Chinese mainland.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the user whose perspective the administrator switches to.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The view type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: The view of the current Alibaba Cloud account.</description></item>
        /// <item><description>1: The view of all accounts in the enterprise.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public int? RoleType { get; set; }

        /// <summary>
        /// <para>The unique ID of the whitelist rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("WhiteRuleId")]
        [Validation(Required=false)]
        public long? WhiteRuleId { get; set; }

    }

}
