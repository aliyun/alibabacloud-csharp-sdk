// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class DescribePreCheckStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data migration, data synchronization, or change tracking task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i03e3zty16i****</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The task code. Specify this parameter to filter the types of subtasks to query for a DTS task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>01</b>: precheck.</description></item>
        /// <item><description><b>02</b>: schema migration or initialization.</description></item>
        /// <item><description><b>03</b>: full data migration or initialization.</description></item>
        /// <item><description><b>04</b>: incremental data migration or synchronization.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01</para>
        /// </summary>
        [NameInMap("JobCode")]
        [Validation(Required=false)]
        public string JobCode { get; set; }

        /// <summary>
        /// <para>The filter condition for fuzzy matching of table names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dewuprop</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The page number. Valid values: an integer greater than <b>0</b> and less than or equal to the maximum value of the Integer data type. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public string PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: <b>20</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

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
        /// <para>rg-aekz4us4iruleja</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The filter condition for schema migration, such as tables, views, and functions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>View</para>
        /// </summary>
        [NameInMap("StructPhase")]
        [Validation(Required=false)]
        public string StructPhase { get; set; }

        /// <summary>
        /// <para>The type of the schema definition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>before</b>: schema migration or initial schema synchronization.</description></item>
        /// <item><description><b>after</b>: DDL operations during incremental data migration or synchronization.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>before</para>
        /// </summary>
        [NameInMap("StructType")]
        [Validation(Required=false)]
        public string StructType { get; set; }

        /// <summary>
        /// <para>Specifies whether the task is a zero-ETL task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: no.</description></item>
        /// <item><description><b>true</b>: yes.</description></item>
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
