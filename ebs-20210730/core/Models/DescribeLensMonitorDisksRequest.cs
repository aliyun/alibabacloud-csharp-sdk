// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class DescribeLensMonitorDisksRequest : TeaModel {
        /// <summary>
        /// <para>The cloud disk category. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cloud: Basic cloud disk.</description></item>
        /// <item><description>cloud_efficiency: Ultra disk.</description></item>
        /// <item><description>cloud_ssd: Standard SSD.</description></item>
        /// <item><description>cloud_essd: ESSD.</description></item>
        /// <item><description>cloud_auto: ESSD AutoPL.</description></item>
        /// <item><description>cloud_essd_entry: ESSD Entry.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_auto</para>
        /// </summary>
        [NameInMap("DiskCategory")]
        [Validation(Required=false)]
        public string DiskCategory { get; set; }

        /// <summary>
        /// <para>The regular expression used to fuzzy match and filter cloud disk IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-cd40hxfu0v*</para>
        /// </summary>
        [NameInMap("DiskIdPattern")]
        [Validation(Required=false)]
        public string DiskIdPattern { get; set; }

        /// <summary>
        /// <para>The IDs of the cloud disks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;d-cd40hxfu0v*****&quot;]</para>
        /// </summary>
        [NameInMap("DiskIds")]
        [Validation(Required=false)]
        public List<string> DiskIds { get; set; }

        /// <summary>
        /// <para>The ECS instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-2zedroc0yv8z19ubnyos</para>
        /// </summary>
        [NameInMap("EcsInstanceId")]
        [Validation(Required=false)]
        public string EcsInstanceId { get; set; }

        /// <summary>
        /// <para>The list of cloud disk event tags, which are used to filter cloud disks that have experienced these event types within the last 24 hours. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NoSnapshot: Data protection.</description></item>
        /// <item><description>BurstIOTriggered: I/O burst.</description></item>
        /// <item><description>CostOptimizationNeeded: Cost optimization.</description></item>
        /// <item><description>DiskSpecNotMatchedWithInstance: Mismatch between instance and cloud disk specifications.</description></item>
        /// <item><description>DiskIONo4kAligned: Non-4K aligned I/O.</description></item>
        /// <item><description>DiskIOHang: I/O hang.</description></item>
        /// <item><description>InstanceIOPSExceedInstanceMaxLimit: Instance IOPS reached the upper limit.</description></item>
        /// <item><description>InstanceBPSExceedInstanceMaxLimit: Instance BPS reached the upper limit.</description></item>
        /// <item><description>DiskIOPSExceedInstanceMaxLimit: Cloud disk IOPS reached the instance upper limit.</description></item>
        /// <item><description>DiskBPSExceedInstanceMaxLimit: Cloud disk BPS reached the instance upper limit.</description></item>
        /// <item><description>DiskIOPSExceedDiskMaxLimit: Cloud disk IOPS reached the cloud disk upper limit.</description></item>
        /// <item><description>DiskBPSExceedDiskMaxLimit: Cloud disk BPS reached the cloud disk upper limit.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("LensTags")]
        [Validation(Required=false)]
        public List<string> LensTags { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page for a paged query. Maximum value: 100.
        /// Default value:</para>
        /// <list type="bullet">
        /// <item><description><ol start="10">
        /// <item><description></description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><para>100 if the specified value is greater than 100.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Set the value to the NextToken value returned from the previous API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the DescribeRegions operation to query the list of regions supported by EBS Lens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
