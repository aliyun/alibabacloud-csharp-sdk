// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ListUserBindInfosResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code that indicates the business processing result. If the call fails, you can use this code along with the error message for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_ERROR</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of restricted logon client information for users.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListUserBindInfosResponseBodyData> Data { get; set; }
        public class ListUserBindInfosResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The Active Directory (AD) domain.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ad.example.com</para>
            /// </summary>
            [NameInMap("AdDomain")]
            [Validation(Required=false)]
            public string AdDomain { get; set; }

            /// <summary>
            /// <para>The number of restricted logon clients.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("BindCount")]
            [Validation(Required=false)]
            public int? BindCount { get; set; }

            /// <summary>
            /// <para>The list of restricted logon clients.</para>
            /// </summary>
            [NameInMap("Clients")]
            [Validation(Required=false)]
            public List<ListUserBindInfosResponseBodyDataClients> Clients { get; set; }
            public class ListUserBindInfosResponseBodyDataClients : TeaModel {
                /// <summary>
                /// <para>The client type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Zero client.</description></item>
                /// <item><description>2: Software client.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ClientType")]
                [Validation(Required=false)]
                public int? ClientType { get; set; }

                /// <summary>
                /// <para>The serial number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ODN49YQCPQYC****</para>
                /// </summary>
                [NameInMap("SerialNumber")]
                [Validation(Required=false)]
                public string SerialNumber { get; set; }

                /// <summary>
                /// <para>uuid</para>
                /// 
                /// <b>Example:</b>
                /// <para>04873D3898B51A7DF2455C1E1DC9****</para>
                /// </summary>
                [NameInMap("Uuid")]
                [Validation(Required=false)]
                public string Uuid { get; set; }

            }

            /// <summary>
            /// <para>directoryId</para>
            /// 
            /// <b>Example:</b>
            /// <para>d-83k2example</para>
            /// </summary>
            [NameInMap("DirectoryId")]
            [Validation(Required=false)]
            public string DirectoryId { get; set; }

            /// <summary>
            /// <para>The convenience account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-001</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

            /// <summary>
            /// <para>The user type. Valid values: SIMPLE and AD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SIMPLE</para>
            /// </summary>
            [NameInMap("UserType")]
            [Validation(Required=false)]
            public string UserType { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>parameter error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID used to locate the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The call was successful.</description></item>
        /// <item><description>false: The call failed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
