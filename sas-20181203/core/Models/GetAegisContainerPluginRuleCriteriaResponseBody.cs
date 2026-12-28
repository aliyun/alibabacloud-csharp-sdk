// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAegisContainerPluginRuleCriteriaResponseBody : TeaModel {
        /// <summary>
        /// <para>The supported search criteria.</para>
        /// </summary>
        [NameInMap("CriteriaList")]
        [Validation(Required=false)]
        public List<GetAegisContainerPluginRuleCriteriaResponseBodyCriteriaList> CriteriaList { get; set; }
        public class GetAegisContainerPluginRuleCriteriaResponseBodyCriteriaList : TeaModel {
            /// <summary>
            /// <para>The name of the corresponding query condition. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>instanceId</b>: Instance ID of the container instance.</description></item>
            /// <item><description><b>clusterId</b>: Instance ID of the cluster.</description></item>
            /// <item><description><b>regionId</b>: The region of the container.</description></item>
            /// <item><description><b>clusterName</b>: The name of the cluster.</description></item>
            /// <item><description><b>clusterType</b>: The type of the cluster.</description></item>
            /// <item><description><b>hostIp</b>: The public IP address.</description></item>
            /// <item><description><b>pod</b>: The pod.</description></item>
            /// <item><description><b>podIp</b>: The IP address of the pod.</description></item>
            /// <item><description><b>containerId</b>: Instance ID of the container.</description></item>
            /// <item><description><b>containerScope</b>: The type of the container.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>containerScope</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The type of the query condition. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>input</b>: The query field must be manually entered.</description></item>
            /// <item><description><b>select</b>: The subtype of the query condition must be selected from the drop-down list.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>select</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The list of values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NO,YES</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public string Values { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DA8133CC-CCA0-5CF2-BF64-FE7D52C44***</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
