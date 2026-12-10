// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class DescribeNisInspectionTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The resource configurations for the inspection.</para>
        /// </summary>
        [NameInMap("CheckResourceList")]
        [Validation(Required=false)]
        public List<DescribeNisInspectionTaskResponseBodyCheckResourceList> CheckResourceList { get; set; }
        public class DescribeNisInspectionTaskResponseBodyCheckResourceList : TeaModel {
            /// <summary>
            /// <para>The inspection rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CheckAll</para>
            /// </summary>
            [NameInMap("CheckScope")]
            [Validation(Required=false)]
            public string CheckScope { get; set; }

            /// <summary>
            /// <para>The type of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EIP</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

        /// <summary>
        /// <para>The creation time. The time follows the yyyy-MM-ddTHH:mm:ssZ format and is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-04-15T03:20:03Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The execution interval of the inspection. Unit: <b>days</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("InspectionInterval")]
        [Validation(Required=false)]
        public string InspectionInterval { get; set; }

        /// <summary>
        /// <para>The name of the inspection task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Default</para>
        /// </summary>
        [NameInMap("InspectionName")]
        [Validation(Required=false)]
        public string InspectionName { get; set; }

        /// <summary>
        /// <para>The category of the inspection plan used by the inspection task. Valid values: basic and customized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>basic</para>
        /// </summary>
        [NameInMap("InspectionProject")]
        [Validation(Required=false)]
        public string InspectionProject { get; set; }

        /// <summary>
        /// <para>The ID of the inspection task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ni-8svmpe0yso2bhzr7fh79</para>
        /// </summary>
        [NameInMap("InspectionTaskId")]
        [Validation(Required=false)]
        public string InspectionTaskId { get; set; }

        /// <summary>
        /// <para>The time when the inspection task is triggered. The time follows the yyyy-MM-ddTHH:mm:ssZ format and is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-04-15T03:20:04Z</para>
        /// </summary>
        [NameInMap("InspectionTriggerTime")]
        [Validation(Required=false)]
        public string InspectionTriggerTime { get; set; }

        /// <summary>
        /// <para>The ID of the latest report.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nir-7c3dd178738a429abe6d</para>
        /// </summary>
        [NameInMap("LastUpdateReportId")]
        [Validation(Required=false)]
        public string LastUpdateReportId { get; set; }

        /// <summary>
        /// <para>The time of the last update. The time follows the yyyy-MM-ddTHH:mm:ssZ format and is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-18T04:06:42Z</para>
        /// </summary>
        [NameInMap("LastUpdateTime")]
        [Validation(Required=false)]
        public string LastUpdateTime { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A7F0D6EC-E19E-58AC-AC9F-08036763960F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The running status of the task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Creating: The task is being created.</para>
        /// </description></item>
        /// <item><description><para>Active: The task is enabled.</para>
        /// </description></item>
        /// <item><description><para>Running: The task is running.</para>
        /// </description></item>
        /// <item><description><para>Inactive: The task is disabled.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Active</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
