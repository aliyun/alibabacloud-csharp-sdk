// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateOrUpdateAssetGroupRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the server group for which you want to modify the server list.</para>
        /// <remarks>
        /// <para>When you modify the relationship between an asset and an asset group, you must specify the ID of the asset group to be modified. You can call the <a href="~~DescribeAllGroups~~">DescribeAllGroups</a> operation to obtain the ID. If you do not specify this parameter, this operation creates an asset group.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>55426</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public long? GroupId { get; set; }

        /// <summary>
        /// <para>The name of the server group for which you want to create or modify the server list.</para>
        /// <remarks>
        /// <para>When you modify the relationship between a server and a server group, you must specify the name of the server group to be modified. You can invoke the <a href="~~DescribeAllGroups~~">DescribeAllGroups</a> operation to obtain the name. If you do not specify the GroupId request parameter, this operation creates an asset group. In this case, you must specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud accounts).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The UUIDs of the servers in the server group to be created or modified. Separate multiple UUIDs with commas (,).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain the UUIDs of servers.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>aq12-<em><b>,s23</b></em></para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string Uuids { get; set; }

    }

}
