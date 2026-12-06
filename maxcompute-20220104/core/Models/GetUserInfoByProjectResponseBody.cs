// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetUserInfoByProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The information about the specified project member.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetUserInfoByProjectResponseBodyData Data { get; set; }
        public class GetUserInfoByProjectResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The user ID of the project member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The name of the user in the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RAM$example_account:example_user</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The security level of the project member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("securityLevel")]
            [Validation(Required=false)]
            public int? SecurityLevel { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ILLEGAL_ARGUMENT</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>projectName cannot be empty</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code returned for an error response. The example value indicates a parameter validation failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use this ID to query request logs and locate exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
