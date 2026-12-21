// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetServiceDictionaryRequest : TeaModel {
        /// <summary>
        /// <para>The metadata dictionary codes to query. The key of the object is the application ID (PID), and the value is a list of dictionary code strings to query for the application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;app1&quot;:[&quot;exc1&quot;]}</para>
        /// </summary>
        [NameInMap("metaKeys")]
        [Validation(Required=false)]
        public Dictionary<string, object> MetaKeys { get; set; }

        /// <summary>
        /// <para>The type of the dictionary to query. Valid values: <c>exception</c> (exception), <c>exceptionType</c> (exception type), <c>exceptionMessage</c> (exception message), <c>sql</c> (SQL statement), and <c>api</c> (API operation).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exception</para>
        /// </summary>
        [NameInMap("metaType")]
        [Validation(Required=false)]
        public string MetaType { get; set; }

    }

}
