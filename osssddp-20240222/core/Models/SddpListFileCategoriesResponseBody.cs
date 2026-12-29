// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpListFileCategoriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of file categories.</para>
        /// </summary>
        [NameInMap("FileCategoryList")]
        [Validation(Required=false)]
        public List<SddpListFileCategoriesResponseBodyFileCategoryList> FileCategoryList { get; set; }
        public class SddpListFileCategoriesResponseBodyFileCategoryList : TeaModel {
            /// <summary>
            /// <para>The file category code. You can obtain it by calling SddpListFileCategories.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public long? Code { get; set; }

            /// <summary>
            /// <para>The name of the file category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Document</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request. You can use it to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
