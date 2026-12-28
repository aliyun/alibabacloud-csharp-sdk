// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyTagWithUuidRequest : TeaModel {
        /// <summary>
        /// <para>The type of the asset to be modified. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ecs</b>: servers, including Alibaba Cloud and non-Alibaba Cloud servers.</description></item>
        /// <item><description><b>cloud_product</b>: cloud services.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify this parameter, the default asset type is <b>ecs</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("MachineTypes")]
        [Validation(Required=false)]
        public string MachineTypes { get; set; }

        /// <summary>
        /// <para>The ID of the member account (Alibaba Cloud account) in the resource folder.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The ID of the tag to be modified.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeGroupedTags~~">DescribeGroupedTags</a> operation to query the ID of the asset tag.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3897941</para>
        /// </summary>
        [NameInMap("TagId")]
        [Validation(Required=false)]
        public string TagId { get; set; }

        /// <summary>
        /// <para>The list of names of the tags to be modified. Separate multiple tag names with commas (,).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeGroupedTags~~">DescribeGroupedTags</a> operation to query the list of names of the asset tags.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ac,ad</para>
        /// </summary>
        [NameInMap("TagList")]
        [Validation(Required=false)]
        public string TagList { get; set; }

        /// <summary>
        /// <para>The configuration information of the servers for host asset tag management. This parameter is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>Target</b>: the UUID of the server to be added or removed.</description></item>
        /// <item><description><b>targetType</b>: the add mode for effective assets. Valid values:<list type="bullet">
        /// <item><description><b>uuid</b>: Add by single server.</description></item>
        /// <item><description><b>groupId</b>: Add by server group.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>flag</b>: the specific operation on the asset. Valid values:<list type="bullet">
        /// <item><description><b>del</b>: Remove the server from the rule.</description></item>
        /// <item><description><b>add</b>: Add the server to the rule.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;target&quot;:&quot;inet-7c676676-06fa-432e-90fb-b802e5d6****&quot;,&quot;targetType&quot;:&quot;uuid&quot;,&quot;flag&quot;:&quot;add&quot;}]</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public string Target { get; set; }

        /// <summary>
        /// <para>The list of UUIDs of the asset instances under the tag to be modified. Separate multiple UUIDs with commas (,).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to query the list of UUIDs of the asset instances under the asset tag. If this parameter is left empty, all asset instances under the tag specified by the <b>TagList</b> parameter are cleared.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>e2737dc3-78f4-4653-a986-dc5fad4b****,c189f0e3-df22-42d5-a73d-02c05667****</para>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public string UuidList { get; set; }

    }

}
