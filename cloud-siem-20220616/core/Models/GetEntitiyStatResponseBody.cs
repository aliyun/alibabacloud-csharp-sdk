// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20220616.Models
{
    public class GetEntitiyStatResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///   {
        ///     &quot;EntityType&quot;: &quot;ip&quot;,
        ///     &quot;EntityNum&quot;: 3,
        ///     &quot;EntityUuid&quot;: &quot;5cde2118666ffda40783ebd7cec9a60a&quot;,
        ///     &quot;IncidentNum&quot;: 1,
        ///     &quot;AlertNum&quot;: 1
        ///   }
        /// ]</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<GetEntitiyStatResponseBodyData> Data { get; set; }
        public class GetEntitiyStatResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of alerts associated with the entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AlertNum")]
            [Validation(Required=false)]
            public long? AlertNum { get; set; }

            /// <summary>
            /// <para>The number of entities.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("EntityNum")]
            [Validation(Required=false)]
            public int? EntityNum { get; set; }

            /// <summary>
            /// <para>The type of the entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ip</para>
            /// </summary>
            [NameInMap("EntityType")]
            [Validation(Required=false)]
            public string EntityType { get; set; }

            /// <summary>
            /// <para>The UUID of the entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5cde2118666ffda40783ebd7cec9a60a</para>
            /// </summary>
            [NameInMap("EntityUuid")]
            [Validation(Required=false)]
            public string EntityUuid { get; set; }

            /// <summary>
            /// <para>The number of incidents associated with the entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IncidentNum")]
            [Validation(Required=false)]
            public long? IncidentNum { get; set; }

        }

        /// <summary>
        /// <para>The message returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9AAA9ED9-78F4-5021-86DC-D51C7511****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request was successful.</description></item>
        /// <item><description>false: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
