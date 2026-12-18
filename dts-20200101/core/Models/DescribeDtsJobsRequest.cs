// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class DescribeDtsJobsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the DTS dedicated cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtscluster_atyl3b5214uk***</para>
        /// </summary>
        [NameInMap("DedicatedClusterId")]
        [Validation(Required=false)]
        public string DedicatedClusterId { get; set; }

        /// <summary>
        /// <para>The type of the destination database instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("DestProductType")]
        [Validation(Required=false)]
        public string DestProductType { get; set; }

        /// <summary>
        /// <para>The environment tag of the DTS instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>normal</b>: Normal.</description></item>
        /// <item><description><b>online</b>: Online.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("DtsBisLabel")]
        [Validation(Required=false)]
        public string DtsBisLabel { get; set; }

        /// <summary>
        /// <para>The ID of the data migration, data synchronization, or change tracking instance.</para>
        /// <remarks>
        /// <para>Separate multiple instance IDs with commas (,). Make sure that the <b>JobType</b> parameter is set as expected.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dtsi03e3zty16i****</para>
        /// </summary>
        [NameInMap("DtsInstanceId")]
        [Validation(Required=false)]
        public string DtsInstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the data migration, data synchronization, or change tracking task.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Separate multiple task IDs with commas (,). Make sure that the <b>JobType</b> parameter is set as expected.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This parameter does not fully support exact filtering by DtsJobId. To query the details of a single task by DtsJobId, call the <a href="https://help.aliyun.com/document_detail/208925.html">DescribeDtsJobDetail</a> operation.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>qa110wq5r93hb49</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The ID of the DTS task.</para>
        /// <remarks>
        /// <para>Generally, you do not need to specify this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>pk13r731m****</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The ID of the source or destination database instance corresponding to the <b>InstanceType</b> request parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-bp1966yuut4w3****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The type of the source or destination database instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The task type of the DTS instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MIGRATION</b>: Data migration (default).</description></item>
        /// <item><description><b>SYNC</b>: Data synchronization.</description></item>
        /// <item><description><b>SUBSCRIBE</b>: Change tracking.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MIGRATION</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>Specifies the sorting basis for the instances when the response contains multiple DTS instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CreateTime</b>: Sorts by the creation time of the tasks.</description></item>
        /// <item><description><b>FinishTime</b>: Sorts by the completion time of the tasks.</description></item>
        /// <item><description><b>duLimit</b> (dedicated cluster tasks): Sorts by the upper limit of DUs used by the DTS tasks. This value is supported only for dedicated clusters.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can also specify the <b>OrderDirection</b> parameter to set the sort order to ascending or descending.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>CreateTime</para>
        /// </summary>
        [NameInMap("OrderColumn")]
        [Validation(Required=false)]
        public string OrderColumn { get; set; }

        /// <summary>
        /// <para>Specifies the sort order of the instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ASC</b>: Ascending order.</description></item>
        /// <item><description><b>DESC</b>: Descending order (default).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASC</para>
        /// </summary>
        [NameInMap("OrderDirection")]
        [Validation(Required=false)]
        public string OrderDirection { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The page number. The value must be greater than <b>0</b> and cannot exceed the maximum value of the Integer data type. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: <b>10</b>, <b>20</b>, and <b>30</b>. Default value: <b>20</b>. Maximum value: <b>30</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The specific content of the query condition.</para>
        /// <remarks>
        /// <para>You must specify the <b>Type</b> parameter in advance to define the query condition.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>dtspk3f13r731m****</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The region where the DTS instance resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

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
        /// <para>The type of the source database instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("SrcProductType")]
        [Validation(Required=false)]
        public string SrcProductType { get; set; }

        /// <summary>
        /// <para>The status of the DTS instance. Valid values:</para>
        /// <para>Status of a data migration task:</para>
        /// <list type="bullet">
        /// <item><description><b>NotStarted</b>: Not started.</description></item>
        /// <item><description><b>Prechecking</b>: Prechecking.</description></item>
        /// <item><description><b>PrecheckFailed</b>: Precheck failed.</description></item>
        /// <item><description><b>PreCheckPass</b>: Precheck passed.</description></item>
        /// <item><description><b>NotConfigured</b>: Not configured.</description></item>
        /// <item><description><b>Migrating</b>: Migrating.</description></item>
        /// <item><description><b>Suspending</b>: Suspending.</description></item>
        /// <item><description><b>MigrationFailed</b>: Migration failed.</description></item>
        /// <item><description><b>Finished</b>: Completed.</description></item>
        /// <item><description><b>Retrying</b>: Retrying.</description></item>
        /// <item><description><b>Upgrade</b>: Upgrading.</description></item>
        /// <item><description><b>Locked</b>: Locked.</description></item>
        /// <item><description><b>Downgrade</b>: Downgrading.</description></item>
        /// </list>
        /// <para>Status of a data synchronization task:</para>
        /// <list type="bullet">
        /// <item><description><b>NotStarted</b>: Not started.</description></item>
        /// <item><description><b>Prechecking</b>: Prechecking.</description></item>
        /// <item><description><b>PrecheckFailed</b>: Precheck failed.</description></item>
        /// <item><description><b>PreCheckPass</b>: Precheck passed.</description></item>
        /// <item><description><b>NotConfigured</b>: Not configured.</description></item>
        /// <item><description><b>Initializing</b>: Initial synchronization in progress.</description></item>
        /// <item><description><b>InitializeFailed</b>: Initial synchronization failed.</description></item>
        /// <item><description><b>Synchronizing</b>: Synchronizing.</description></item>
        /// <item><description><b>Failed</b>: Synchronization failed.</description></item>
        /// <item><description><b>Suspending</b>: Suspending.</description></item>
        /// <item><description><b>Modifying</b>: Modifying synchronization objects.</description></item>
        /// <item><description><b>Finished</b>: Completed.</description></item>
        /// <item><description><b>Retrying</b>: Retrying.</description></item>
        /// <item><description><b>Upgrade</b>: Upgrading.</description></item>
        /// <item><description><b>Locked</b>: Locked.</description></item>
        /// <item><description><b>Downgrade</b>: Downgrading.</description></item>
        /// </list>
        /// <para>Status of a change tracking task:</para>
        /// <list type="bullet">
        /// <item><description><b>NotConfigured</b>: Not configured.</description></item>
        /// <item><description><b>NotStarted</b>: Not started.</description></item>
        /// <item><description><b>Prechecking</b>: Prechecking.</description></item>
        /// <item><description><b>PrecheckFailed</b>: Precheck failed.</description></item>
        /// <item><description><b>PreCheckPass</b>: Precheck passed.</description></item>
        /// <item><description><b>Starting</b>: Starting.</description></item>
        /// <item><description><b>Normal</b>: Normal.</description></item>
        /// <item><description><b>Retrying</b>: Retrying.</description></item>
        /// <item><description><b>Abnormal</b>: Abnormal.</description></item>
        /// <item><description><b>Upgrade</b>: Upgrading.</description></item>
        /// <item><description><b>Locked</b>: Locked.</description></item>
        /// <item><description><b>Downgrade</b>: Downgrading.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Migrating</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tag search condition in JSON format.</para>
        /// <remarks>
        /// <para>You can call the <b>ListTagResources</b> operation to query the keys and values of tags.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[     {         &quot;key&quot;: &quot;testK&quot;,         &quot;value&quot;: &quot;testV&quot;     }  ]</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>Specifies the query condition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>instance</b>: queries by DTS instance ID.</description></item>
        /// <item><description><b>name</b>: queries by DTS instance name. Fuzzy match is supported.</description></item>
        /// <item><description><b>srcRds</b>: queries by the ID of the source RDS instance.</description></item>
        /// <item><description><b>rds</b>: queries by the ID of the destination RDS instance.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must specify the <b>Params</b> parameter to define the specific content of the query condition.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>instance</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>Specifies whether to exclude task objects from the response parameters (the <b>DbObject</b> parameter is not returned). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes. The <b>DbObject</b> parameter is not included in the response.</description></item>
        /// <item><description><b>false</b>: No. The <b>DbObject</b> parameter is included in the response, which can improve the response speed of the operation.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("WithoutDbList")]
        [Validation(Required=false)]
        public bool? WithoutDbList { get; set; }

        /// <summary>
        /// <para>Specifies whether the task is a seamless integration (Zero-ETL) task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: No.</description></item>
        /// <item><description><b>true</b>: Yes.</description></item>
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
