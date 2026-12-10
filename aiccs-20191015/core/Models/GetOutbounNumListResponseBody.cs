// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiccs20191015.Models
{
    public class GetOutbounNumListResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The information about the number list.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetOutbounNumListResponseBodyData Data { get; set; }
        public class GetOutbounNumListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The information about the caller numbers.</para>
            /// </summary>
            [NameInMap("Num")]
            [Validation(Required=false)]
            public List<GetOutbounNumListResponseBodyDataNum> Num { get; set; }
            public class GetOutbounNumListResponseBodyDataNum : TeaModel {
                /// <summary>
                /// <para>The description of the caller number, which indicates the location information.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hangzhou, Zhejiang</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The type of the caller number. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: number.</description></item>
                /// <item><description><b>2</b>: number group.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public int? Type { get; set; }

                /// <summary>
                /// <para>The caller number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>07512234****</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The information about the number groups.</para>
            /// </summary>
            [NameInMap("NumGroup")]
            [Validation(Required=false)]
            public List<GetOutbounNumListResponseBodyDataNumGroup> NumGroup { get; set; }
            public class GetOutbounNumListResponseBodyDataNumGroup : TeaModel {
                /// <summary>
                /// <para>The description of the number group, which indicates the name of the number group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Jella</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The type of the number group. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: number.</description></item>
                /// <item><description><b>2</b>: number group.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public int? Type { get; set; }

                /// <summary>
                /// <para>The ID of the number group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7688****</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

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
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EE338D98-9BD3-4413-B165</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
