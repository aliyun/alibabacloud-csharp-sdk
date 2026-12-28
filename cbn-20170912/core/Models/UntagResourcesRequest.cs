// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class UntagResourcesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to delete all tags. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No. This is the default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when <b>TagKey.N</b> is empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("All")]
        [Validation(Required=false)]
        public bool? All { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The region ID of the resource.</para>
        /// <para>This parameter is not required when the resource type is Cen or BandwidthPackage. It is required for other resource types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource ID. Valid values of <b>N</b> are <b>1</b> to <b>50</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;cen-7qthudw0ll6jmc****&quot;]</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// <para><b>Cen</b>: Cloud Enterprise Network (CEN) instance.</para>
        /// <para><b>BandwidthPackage</b>: bandwidth plan instance.</para>
        /// <para><b>TransitRouter</b>: transit router instance.</para>
        /// <para><b>TransitRouterVpcAttachment</b>: VPC connection instance.</para>
        /// <para><b>TransitRouterVbrAttachment</b>: VBR connection instance.</para>
        /// <para><b>TransitRouterPeerAttachment</b>: inter-region connection instance.</para>
        /// <para><b>TransitRouterVpnAttachment</b>: VPN connection instance.</para>
        /// <para><b>TransitRouterRouteTable</b>: route table instance.</para>
        /// <para><b>Flowlog</b>: flow log instance.</para>
        /// <para><b>TransitRouterMulticastDomain</b>: multicast domain instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cen</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The tag key.</para>
        /// <para>A tag key can be up to 64 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
        /// <para>If you specify multiple tag keys, the relationship between them is <b>OR</b>. Valid values of <b>N</b>: <b>1</b> to <b>20</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Name&quot;]</para>
        /// </summary>
        [NameInMap("TagKey")]
        [Validation(Required=false)]
        public List<string> TagKey { get; set; }

    }

}
