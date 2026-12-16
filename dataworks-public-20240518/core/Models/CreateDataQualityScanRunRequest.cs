// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateDataQualityScanRunRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data quality monitoring task to run. This parameter is required. Call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityScans">ListDataQualityScans</a> operation to query the quality monitoring tasks in the destination workspace, read the <c>Id</c> from the target record in <c>PageInfo.DataQualityScans[]</c>, and use the corresponding <c>ProjectId</c> to submit the run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000001</para>
        /// </summary>
        [NameInMap("DataQualityScanId")]
        [Validation(Required=false)]
        public long? DataQualityScanId { get; set; }

        /// <summary>
        /// <para>The parameter settings used during the actual run. The <c>triggerTime</c> parameter is required.</para>
        /// </summary>
        [NameInMap("Parameters")]
        [Validation(Required=false)]
        public List<CreateDataQualityScanRunRequestParameters> Parameters { get; set; }
        public class CreateDataQualityScanRunRequestParameters : TeaModel {
            /// <summary>
            /// <para>The parameter name. Supported parameters:</para>
            /// <list type="bullet">
            /// <item><description>triggerTime</description></item>
            /// </list>
            /// <para>Other scheduling parameters are not supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>triggerTime</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The value of the run parameter. If <c>Name</c> is <c>triggerTime</c>, specify the millisecond-level UNIX timestamp corresponding to the scheduling time as a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1775812636000</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The project ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The scheduling resource group used during the runtime of the data quality monitoring task. This parameter shares the same data structure as the scheduling API.</para>
        /// </summary>
        [NameInMap("RuntimeResource")]
        [Validation(Required=false)]
        public CreateDataQualityScanRunRequestRuntimeResource RuntimeResource { get; set; }
        public class CreateDataQualityScanRunRequestRuntimeResource : TeaModel {
            /// <summary>
            /// <para>The reserved compute unit (CU) configuration when the resource group runs the data quality monitoring task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.25</para>
            /// </summary>
            [NameInMap("Cu")]
            [Validation(Required=false)]
            public float? Cu { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e9455a13-ff00-4965-833c-337546ba4854</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The image settings when the resource group is used to run the data quality monitoring task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-xxxxxx</para>
            /// </summary>
            [NameInMap("Image")]
            [Validation(Required=false)]
            public string Image { get; set; }

        }

    }

}
