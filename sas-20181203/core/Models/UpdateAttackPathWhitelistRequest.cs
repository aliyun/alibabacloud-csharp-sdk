// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateAttackPathWhitelistRequest : TeaModel {
        /// <summary>
        /// <para>The list of cloud service assets in the attack path.</para>
        /// </summary>
        [NameInMap("AttackPathAssetList")]
        [Validation(Required=false)]
        public List<UpdateAttackPathWhitelistRequestAttackPathAssetList> AttackPathAssetList { get; set; }
        public class UpdateAttackPathWhitelistRequestAttackPathAssetList : TeaModel {
            /// <summary>
            /// <para>The subtype of the cloud service asset.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCloudAssetInstances~~">ListCloudAssetInstances</a> operation to query the subtype of the cloud service asset.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetSubType")]
            [Validation(Required=false)]
            public int? AssetSubType { get; set; }

            /// <summary>
            /// <para>The type of the cloud service asset.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCloudAssetInstances~~">ListCloudAssetInstances</a> operation to query the type of the cloud service asset.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

            /// <summary>
            /// <para>Instance ID of the cloud service asset instance.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCloudAssetInstances~~">ListCloudAssetInstances</a> operation to query instance ID of the cloud service asset instance.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>i-8vb0e8qdaj0yyxjo****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The node type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>start</b>: start node</description></item>
            /// <item><description><b>end</b>: end node</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>start</para>
            /// </summary>
            [NameInMap("NodeType")]
            [Validation(Required=false)]
            public string NodeType { get; set; }

            /// <summary>
            /// <para>The region ID of the cloud service asset instance.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCloudAssetInstances~~">ListCloudAssetInstances</a> operation to query the region ID of the cloud service asset instance.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The vendor of the cloud service asset.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCloudAssetInstances~~">ListCloudAssetInstances</a> operation to query the vendor of the cloud service asset.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public int? Vendor { get; set; }

        }

        /// <summary>
        /// <para>The ID of the attack path whitelist.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListAttackPathWhitelist~~">ListAttackPathWhitelist</a> operation to query the ID of the attack path whitelist.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apwl-b33dec0acf9b42aabde032d656c0****</para>
        /// </summary>
        [NameInMap("AttackPathWhitelistId")]
        [Validation(Required=false)]
        public string AttackPathWhitelistId { get; set; }

        /// <summary>
        /// <para>The path name.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListAvailableAttackPath~~">ListAvailableAttackPath</a> operation to query the path name.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ecs_get_credential_by_create_login_profile</para>
        /// </summary>
        [NameInMap("PathName")]
        [Validation(Required=false)]
        public string PathName { get; set; }

        /// <summary>
        /// <para>The path type.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListAvailableAttackPath~~">ListAvailableAttackPath</a> operation to query the path type.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>role_escalation</para>
        /// </summary>
        [NameInMap("PathType")]
        [Validation(Required=false)]
        public string PathType { get; set; }

        /// <summary>
        /// <para>The remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts (Alibaba Cloud account) in the resource folder.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The name of the whitelist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("WhitelistName")]
        [Validation(Required=false)]
        public string WhitelistName { get; set; }

        /// <summary>
        /// <para>The whitelist type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ALL_ASSET</b>: all assets</description></item>
        /// <item><description><b>PART_ASSET</b>: partial assets</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ALL_ASSET</para>
        /// </summary>
        [NameInMap("WhitelistType")]
        [Validation(Required=false)]
        public string WhitelistType { get; set; }

    }

}
