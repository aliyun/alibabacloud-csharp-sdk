// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ModifyDtsJobAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>Ensures the idempotence of the request. You can generate a parameter value from your client to ensure that the value is unique across different requests. <b>ClientToken</b> supports only ASCII characters and can be up to 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c593ea1-3bea-11e9-b96b-88e9fe63****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform full data migration or initial full data synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DataInitialization")]
        [Validation(Required=false)]
        public bool? DataInitialization { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform incremental data migration or synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: No.</description></item>
        /// <item><description><b>true</b>: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DataSynchronization")]
        [Validation(Required=false)]
        public bool? DataSynchronization { get; set; }

        /// <summary>
        /// <para>The modified synchronization objects. The value is a JSON string. For more information about the definition, see <a href="https://help.aliyun.com/document_detail/209545.html">Objects for data migration, synchronization, and change tracking</a>.</para>
        /// <list type="bullet">
        /// <item><description>The original DbList is overwritten by the new DbList. Make sure that the new DbList contains all the objects to be synchronized. Otherwise, synchronization objects may be lost. Proceed with caution.</description></item>
        /// <item><description>We recommend that you call the <a href="https://help.aliyun.com/document_detail/208925.html">DescribeDtsJobDetail</a> operation to query the current synchronization objects in advance, and then specify the modified synchronization objects based on your business requirements. For example, if the current objects are Table A and Table B, and you want to add Table C, you must specify Table A, Table B, and Table C in this parameter.</description></item>
        /// <item><description>The DbList parameter supports up to 1 MB of data.</description></item>
        /// <item><description>If the DbList contains filter conditions, the total length of the DbList, including the filter conditions, can be up to 1 MB.</description></item>
        /// <item><description>For distributed tasks, such as data migration or synchronization tasks whose source is PolarDB-X 1.0, the DbList is split based on physical table shards to generate multiple subtasks. The DbList of each subtask supports up to 1 MB of data.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dtstest&quot;:{&quot;name&quot;:&quot;dtstest&quot;,&quot;all&quot;:true}}</para>
        /// </summary>
        [NameInMap("DbList")]
        [Validation(Required=false)]
        public Dictionary<string, object> DbList { get; set; }

        /// <summary>
        /// <para>The instance ID of the data synchronization instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtsbi6e22ay243****</para>
        /// </summary>
        [NameInMap("DtsInstanceId")]
        [Validation(Required=false)]
        public string DtsInstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the synchronization task. You can call the <a href="https://help.aliyun.com/document_detail/209702.html">DescribeDtsJobs</a> operation to query the task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fpx1149rw7p***</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The ETL operator column reference. This is a dedicated field for T+1 business scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;configKeyMap&quot;: [
        ///     {
        ///       &quot;moduleCode&quot;: &quot;03&quot;,
        ///       &quot;etlOperatorColumnReference&quot;: &quot;etlOperatorColumnReference&quot;,
        ///       &quot;etlOperatorSetting&quot;: &quot;etlOperatorSetting&quot;
        ///     },
        ///     {
        ///       &quot;moduleCode&quot;: &quot;07&quot;,
        ///       &quot;etlOperatorColumnReference&quot;: &quot;etlOperatorColumnReference&quot;,
        ///       &quot;etlOperatorSetting&quot;: &quot;etlOperatorSetting&quot;
        ///     }
        ///   ],
        ///   &quot;amp.increment.replicator.compare.all.columns.enable&quot;: false,
        ///   &quot;srcNetType&quot;: &quot;VPC&quot;,
        ///   &quot;etlOperatorColumnReference&quot;: {
        ///     &quot;MODIFY_TIME&quot;: [
        ///       {
        ///         &quot;datasynchron.test_timing_user_000&quot;: &quot;user_create_date&quot;
        ///       },
        ///       {
        ///         &quot;datasynchron.test_timing_user_001&quot;: &quot;user_create_date&quot;
        ///       },
        ///       {
        ///         &quot;datasynchron.test_timing_user_002&quot;: &quot;user_create_date&quot;
        ///       },
        ///       {
        ///         &quot;datasynchron.test_timing_user_003&quot;: &quot;user_create_date&quot;
        ///       }
        ///     ]
        ///   },
        ///   &quot;destNetType&quot;: &quot;VPC&quot;,
        ///   &quot;originalSrcDbInst&quot;: &quot;sg-sit-db2-primary.mysql.polardb.rds.aliyuncs.com&quot;,
        ///   &quot;etlOperatorSetting&quot;: &quot;adb_time_travel&quot;,
        ///   &quot;sjobUseJobTask&quot;: &quot;1&quot;,
        ///   &quot;srcVpcNetMappingInst&quot;: &quot;172.19.XXX.XXX:4261&quot;,
        ///   &quot;destVpcNetMappingInst&quot;: &quot;172.19.XXX.XXX:4260&quot;,
        ///   &quot;useJobTask&quot;: &quot;1&quot;
        /// }</para>
        /// </summary>
        [NameInMap("EtlOperatorColumnReference")]
        [Validation(Required=false)]
        public string EtlOperatorColumnReference { get; set; }

        /// <summary>
        /// <para>The OSS URL of the synchronization file.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://db-list-os-file.oss-cn-shanghai.aliyuncs.com/8e42_12185******43989">http://db-list-os-file.oss-cn-shanghai.aliyuncs.com/8e42_12185******43989</a>_************</para>
        /// </summary>
        [NameInMap("FileOssUrl")]
        [Validation(Required=false)]
        public Stream FileOssUrlObject { get; set; }

        /// <summary>
        /// <para>The name of the table to be filtered.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testtable</para>
        /// </summary>
        [NameInMap("FilterTableName")]
        [Validation(Required=false)]
        public string FilterTableName { get; set; }

        /// <summary>
        /// <para>Specifies the method to modify the synchronization task. If you do not specify this parameter, the synchronization objects are modified by default. If you set this parameter to UPDATE_RESERVED, the reserved parameters are modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UPDATE_RESERVED</para>
        /// </summary>
        [NameInMap("ModifyTypeEnum")]
        [Validation(Required=false)]
        public string ModifyTypeEnum { get; set; }

        /// <summary>
        /// <para>Specifies whether to restart the task immediately after the modification. Default value: false. A value of true indicates that the task is restarted immediately after the modification. This is allowed only when the task is in the running state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("NeedRestart")]
        [Validation(Required=false)]
        public bool? NeedRestart { get; set; }

        /// <summary>
        /// <para>The regular expression used to identify shadow temporary tables. The value must be a valid Java regular expression, cannot be empty, and can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>^#[a-zA-Z0-9_]+$</para>
        /// </summary>
        [NameInMap("OnlineDdlShadowTableRule")]
        [Validation(Required=false)]
        public string OnlineDdlShadowTableRule { get; set; }

        /// <summary>
        /// <para>The regular expression used to identify trash temporary tables. The validation rules are the same as those for the OnlineDdlShadowTableRule parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>^#[a-zA-Z0-9_]+$</para>
        /// </summary>
        [NameInMap("OnlineDdlTrashTableRule")]
        [Validation(Required=false)]
        public string OnlineDdlTrashTableRule { get; set; }

        /// <summary>
        /// <para>The region where the instance resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The reserved parameters of DTS. The update method is addition rather than overwrite. The format is a MAP JSON string. You can specify this parameter to implement special requirements, such as whether to automatically start the precheck. The usage is similar to the Reserve parameter. For more information, see <a href="https://help.aliyun.com/document_detail/273111.html">Reserve parameter description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;definer&quot;: false,&quot;syncArchitecture&quot;: &quot;oneway&quot;,&quot;whitelist.dms.online.ddl.enable&quot;: false,&quot;destSSL&quot;: &quot;0&quot;,&quot;triggerMode&quot;: &quot;manual&quot;,&quot;sqlparser.dms.original.ddl&quot;: true,&quot;whitelist.ghost.online.ddl.enable&quot;: false,&quot;privilegeMigration&quot;: false,&quot;maxRetryTime&quot;: 43200,&quot;srcSSL&quot;: &quot;0&quot;,&quot;autoStartModulesAfterConfig&quot;: &quot;none&quot;}</para>
        /// </summary>
        [NameInMap("Reserved")]
        [Validation(Required=false)]
        public string Reserved { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzawhxxc****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the parsing of original DDL statements for DMS online DDL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SqlparserDmsOriginalDdl")]
        [Validation(Required=false)]
        public bool? SqlparserDmsOriginalDdl { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the parsing of original DDL statements for gh-ost online DDL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SqlparserGhostOriginalDdl")]
        [Validation(Required=false)]
        public bool? SqlparserGhostOriginalDdl { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform schema migration or initial schema synchronization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("StructureInitialization")]
        [Validation(Required=false)]
        public bool? StructureInitialization { get; set; }

        /// <summary>
        /// <para>Specifies the synchronization direction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Forward</b>: Forward synchronization.</description></item>
        /// <item><description><b>Reverse</b>: Reverse synchronization.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Default value: <b>Forward</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required only when the synchronization topology of the data synchronization instance is two-way synchronization.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Forward</para>
        /// </summary>
        [NameInMap("SynchronizationDirection")]
        [Validation(Required=false)]
        public string SynchronizationDirection { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the whitelist for DMS online DDL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WhitelistDmsOnlineDdlEnable")]
        [Validation(Required=false)]
        public bool? WhitelistDmsOnlineDdlEnable { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the whitelist for gh-ost online DDL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WhitelistGhostOnlineDdlEnable")]
        [Validation(Required=false)]
        public bool? WhitelistGhostOnlineDdlEnable { get; set; }

        /// <summary>
        /// <para>Specifies whether the node is a seamless integration (Zero-ETL) node. Valid values:</para>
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
