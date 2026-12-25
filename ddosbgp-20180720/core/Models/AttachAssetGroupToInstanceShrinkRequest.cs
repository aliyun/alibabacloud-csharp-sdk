// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddosbgp20180720.Models
{
    public class AttachAssetGroupToInstanceShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The information about the asset groups to associate.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("AssetGroupList")]
        [Validation(Required=false)]
        public string AssetGroupListShrink { get; set; }

        /// <summary>
        /// <para>The ID of the purchased Anti-DDoS Origin instance with which you want to associate the asset group. The ID is prefixed with ddosbgp-cn-.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/118698.html">DescribeInstanceList</a> operation to query the IDs of existing instances. If no available instance is found, purchase an instance on the Anti-DDoS Origin 2.0 buy page first.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ddosbgp-cn-n6w1r7nz****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The region ID of the Anti-DDoS Origin instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/118703.html">DescribeRegions</a> operation to query all region IDs supported by Anti-DDoS Origin.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
