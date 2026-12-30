// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeApsResourceGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of resource group information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeApsResourceGroupsResponseBodyData Data { get; set; }
        public class DescribeApsResourceGroupsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of resource groups.</para>
            /// </summary>
            [NameInMap("ResourceGroups")]
            [Validation(Required=false)]
            public List<DescribeApsResourceGroupsResponseBodyDataResourceGroups> ResourceGroups { get; set; }
            public class DescribeApsResourceGroupsResponseBodyDataResourceGroups : TeaModel {
                /// <summary>
                /// <para>Indicates whether the resource group is available. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>True</b>: Available.</description></item>
                /// <item><description><b>False</b>: Unavailable.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>True</para>
                /// </summary>
                [NameInMap("Available")]
                [Validation(Required=false)]
                public bool? Available { get; set; }

                /// <summary>
                /// <para>The list of resource gradient values.</para>
                /// </summary>
                [NameInMap("CuOptions")]
                [Validation(Required=false)]
                public List<long?> CuOptions { get; set; }

                /// <summary>
                /// <para>The name of the resource group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("GroupName")]
                [Validation(Required=false)]
                public string GroupName { get; set; }

                /// <summary>
                /// <para>The type of the resource group. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>Interactive</b></description></item>
                /// <item><description><b>Job</b><remarks>
                /// <para>For more information about Data Lakehouse Edition resource groups, see <a href="https://help.aliyun.com/document_detail/428610.html">Resource group overview</a>.</para>
                /// </remarks>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Job</para>
                /// </summary>
                [NameInMap("GroupType")]
                [Validation(Required=false)]
                public string GroupType { get; set; }

                /// <summary>
                /// <para>The remaining compute resource. Unit: ACU.</para>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("LeftComputeResource")]
                [Validation(Required=false)]
                public int? LeftComputeResource { get; set; }

                /// <summary>
                /// <para>The maximum reserved compute resource. Unit: ACU.</para>
                /// <list type="bullet">
                /// <item><description>When GroupType is <b>Interactive</b>, the maximum reserved compute resource is the current unallocated resource of the cluster, and the step size is 16 ACU.</description></item>
                /// <item><description>When GroupType is <b>Job</b>, the maximum reserved compute resource is the current unallocated resource of the cluster, and the step size is 8 ACU.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>512</para>
                /// </summary>
                [NameInMap("MaxComputeResource")]
                [Validation(Required=false)]
                public int? MaxComputeResource { get; set; }

                /// <summary>
                /// <para>The minimum reserved compute resource. Unit: ACU.</para>
                /// <list type="bullet">
                /// <item><description>When GroupType is <b>Interactive</b>, the minimum reserved compute resource is 16 ACU.</description></item>
                /// <item><description>When GroupType is <b>Job</b>, the minimum reserved compute resource is 0 ACU.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("MinComputeResource")]
                [Validation(Required=false)]
                public int? MinComputeResource { get; set; }

            }

            /// <summary>
            /// <para>The step size of the resource group. Unit: ACU.</para>
            /// <list type="bullet">
            /// <item><description>When GroupType is <b>Interactive</b>, the step size is 16 ACU.</description></item>
            /// <item><description>When GroupType is <b>Job</b>, the step size is 8 ACU.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("Step")]
            [Validation(Required=false)]
            public long? Step { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public long? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The additional information about the call result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Success: The request is successful.</description></item>
        /// <item><description>Specific error code: An exception occurred during the request.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6FC370D7-1D4C-5A8E-805E-F73366382C66</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>True</b>: Successful.</description></item>
        /// <item><description><b>False</b>: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
