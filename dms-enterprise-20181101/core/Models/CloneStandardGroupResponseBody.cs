// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class CloneStandardGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>403</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>34E01EDD-6A16-4CF0-9541-C644D1BE01AA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The newly cloned rule set.</para>
        /// </summary>
        [NameInMap("StandardGroup")]
        [Validation(Required=false)]
        public CloneStandardGroupResponseBodyStandardGroup StandardGroup { get; set; }
        public class CloneStandardGroupResponseBodyStandardGroup : TeaModel {
            /// <summary>
            /// <para>The DPI engine type of the instance. For more information about the valid values, see <a href="https://www.alibabacloud.com/help/en/dms/developer-reference/dbtype-parameter">DbType metric description</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mysql</para>
            /// </summary>
            [NameInMap("DbType")]
            [Validation(Required=false)]
            public string DbType { get; set; }

            /// <summary>
            /// <para>The description of the rule set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Group for instances in finance production environment</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the security rule set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>41****</para>
            /// </summary>
            [NameInMap("GroupId")]
            [Validation(Required=false)]
            public long? GroupId { get; set; }

            /// <summary>
            /// <para>The control mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NONE_CONTROL</b>: Flexible management.</description></item>
            /// <item><description><b>STABLE</b>: Stable change.</description></item>
            /// <item><description><b>COMMON</b>: Security collaboration.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMMON</para>
            /// </summary>
            [NameInMap("GroupMode")]
            [Validation(Required=false)]
            public string GroupMode { get; set; }

            /// <summary>
            /// <para>The name of the rule set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>finance-production</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The user ID of the last modifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>51****</para>
            /// </summary>
            [NameInMap("LastModifierId")]
            [Validation(Required=false)]
            public long? LastModifierId { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.</description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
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
