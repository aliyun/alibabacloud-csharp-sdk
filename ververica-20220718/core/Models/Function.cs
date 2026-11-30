// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class Function : TeaModel {
        /// <summary>
        /// <para>The name of the function implementation class.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>com.example.flink.MyFunction</para>
        /// </summary>
        [NameInMap("className")]
        [Validation(Required=false)]
        public string ClassName { get; set; }

        /// <summary>
        /// <para>The description of the function.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom function description</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>FUNCTION_LANGUAGE_INVALID: <c>FUNCTION_LANGUAGE_INVALID = 0;</c>, FUNCTION_LANGUAGE_JAVA: <c>FUNCTION_LANGUAGE_JAVA = 1;</c>, FUNCTION_LANGUAGE_SCALA: <c>FUNCTION_LANGUAGE_SCALA = 2;</c>, FUNCTION_LANGUAGE_PYTHON: <c>FUNCTION_LANGUAGE_PYTHON = 3;</c></para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FUNCTION_LANGUAGE_JAVA</para>
        /// </summary>
        [NameInMap("functionLanguage")]
        [Validation(Required=false)]
        public string FunctionLanguage { get; set; }

        /// <summary>
        /// <para>FUNCTION_TYPE_INVALID: <c>FUNCTION_TYPE_INVALID = 0;</c>, FUNCTION_TYPE_FLINK: <c>FUNCTION_TYPE_FLINK = 1;</c>, FUNCTION_TYPE_UNKNOWN_EXTERNAL: <c>FUNCTION_TYPE_UNKNOWN_EXTERNAL = 2;</c></para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FUNCTION_TYPE_FLINK</para>
        /// </summary>
        [NameInMap("functionType")]
        [Validation(Required=false)]
        public string FunctionType { get; set; }

        /// <summary>
        /// <para>The timestamp of the last modification of the function.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794225600000</para>
        /// </summary>
        [NameInMap("gmtModified")]
        [Validation(Required=false)]
        public long? GmtModified { get; set; }

        /// <summary>
        /// <para>The name of the function.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>myFunction</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
