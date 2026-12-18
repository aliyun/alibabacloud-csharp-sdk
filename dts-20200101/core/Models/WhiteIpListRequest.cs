// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class WhiteIpListRequest : TeaModel {
        /// <summary>
        /// <para>The Alibaba Cloud account ID of the destination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("DestAliyunUid")]
        [Validation(Required=false)]
        public string DestAliyunUid { get; set; }

        /// <summary>
        /// <para>The ID of the primary vSwitch for the destination VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("DestPrimaryVswId")]
        [Validation(Required=false)]
        public string DestPrimaryVswId { get; set; }

        /// <summary>
        /// <para>The name of the destination role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ram-for-dts-sq</para>
        /// </summary>
        [NameInMap("DestRoleName")]
        [Validation(Required=false)]
        public string DestRoleName { get; set; }

        /// <summary>
        /// <para>The ID of the secondary vSwitch for the destination VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("DestSecondaryVswId")]
        [Validation(Required=false)]
        public string DestSecondaryVswId { get; set; }

        /// <summary>
        /// <para>The ID of the destination VPC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-example1234567890</para>
        /// </summary>
        [NameInMap("DestVpcId")]
        [Validation(Required=false)]
        public string DestVpcId { get; set; }

        /// <summary>
        /// <para>The region ID of the destination instance. For more details, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the destination instance is a self-managed database or a third-party ApsaraDB that has a public IP address, you can set this parameter to <b>cn-hangzhou</b> or the ID of the area that is geographically closest to the database.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required when the DTS task is a migration or synchronization task.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DestinationRegion")]
        [Validation(Required=false)]
        public string DestinationRegion { get; set; }

        /// <summary>
        /// <para>The region ID of the source instance. For more details, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// <remarks>
        /// <para>If the source instance is a self-managed database or a third-party ApsaraDB that has a public IP address, you can set this parameter to <b>cn-hangzhou</b> or the ID of the area that is geographically closest to the database.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The region ID of the DTS instance. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek26mat2ldb4oy</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account ID of the source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1971721963139419</para>
        /// </summary>
        [NameInMap("SrcAliyunUid")]
        [Validation(Required=false)]
        public string SrcAliyunUid { get; set; }

        /// <summary>
        /// <para>The ID of the primary vSwitch for the source VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("SrcPrimaryVswId")]
        [Validation(Required=false)]
        public string SrcPrimaryVswId { get; set; }

        /// <summary>
        /// <para>The name of the source role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ram-for-dts</para>
        /// </summary>
        [NameInMap("SrcRoleName")]
        [Validation(Required=false)]
        public string SrcRoleName { get; set; }

        /// <summary>
        /// <para>The ID of the secondary vSwitch for the source VPC NAT gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-example1234567890</para>
        /// </summary>
        [NameInMap("SrcSecondaryVswId")]
        [Validation(Required=false)]
        public string SrcSecondaryVswId { get; set; }

        /// <summary>
        /// <para>The ID of the source VPC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-example1234567890</para>
        /// </summary>
        [NameInMap("SrcVpcId")]
        [Validation(Required=false)]
        public string SrcVpcId { get; set; }

        /// <summary>
        /// <para>The connection method of the self-managed database or third-party ApsaraDB. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>internet</b>: Internet.</description></item>
        /// <item><description><b>vpc</b>: Express Connect, VPN gateway, or Smart Access Gateway.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>Specifies whether the task is a seamless integration (Zero-ETL) task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ZeroEtlJob")]
        [Validation(Required=false)]
        public bool? ZeroEtlJob { get; set; }

    }

}
