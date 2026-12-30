// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CreateApsHiveJobRequest : TeaModel {
        /// <summary>
        /// <para>The advanced configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test.adv.config=value</para>
        /// </summary>
        [NameInMap("AdvancedConfig")]
        [Validation(Required=false)]
        public string AdvancedConfig { get; set; }

        /// <summary>
        /// <para>The policy for handling databases or tables with the same name at the destination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Intercept: Reports an error and pauses the migration.
        /// Ignore: Ignores the conflict and continues to migrate the related databases and tables.
        /// Skip: Skips the related databases and tables and migrates only the others</para>
        /// </summary>
        [NameInMap("ConflictStrategy")]
        [Validation(Required=false)]
        public string ConflictStrategy { get; set; }

        /// <summary>
        /// <para>The ID of the AnalyticDB for MySQL cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The ID of the data source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>40</para>
        /// </summary>
        [NameInMap("DatasourceId")]
        [Validation(Required=false)]
        public long? DatasourceId { get; set; }

        /// <summary>
        /// <para>The number of ACUs required for the migration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("FullComputeUnit")]
        [Validation(Required=false)]
        public string FullComputeUnit { get; set; }

        /// <summary>
        /// <para>The full OSS path of the destination data lakehouse.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("OssLocation")]
        [Validation(Required=false)]
        public string OssLocation { get; set; }

        /// <summary>
        /// <para>The number of parallel tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("Parallelism")]
        [Validation(Required=false)]
        public int? Parallelism { get; set; }

        /// <summary>
        /// <para>The ID of the region where the O&amp;M event is located.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/143074.html">DescribeRegions</a> operation to view the regions and zones supported by AnalyticDB for MySQL, including region IDs.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The name of the resource group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user_default</para>
        /// </summary>
        [NameInMap("ResourceGroup")]
        [Validation(Required=false)]
        public string ResourceGroup { get; set; }

        /// <summary>
        /// <para>The expression for allowed synchronization objects.</para>
        /// 
        /// <b>Example:</b>
        /// <para>doctest_1234567_20261201_1200.*</para>
        /// </summary>
        [NameInMap("SyncAllowExpression")]
        [Validation(Required=false)]
        public string SyncAllowExpression { get; set; }

        /// <summary>
        /// <para>The expression for allowed synchronization objects.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abc</para>
        /// </summary>
        [NameInMap("SyncDenyExpression")]
        [Validation(Required=false)]
        public string SyncDenyExpression { get; set; }

        /// <summary>
        /// <para>The type of the destination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("TargetType")]
        [Validation(Required=false)]
        public string TargetType { get; set; }

        /// <summary>
        /// <para>The name of the workload.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx-20240224100253</para>
        /// </summary>
        [NameInMap("WorkloadName")]
        [Validation(Required=false)]
        public string WorkloadName { get; set; }

    }

}
