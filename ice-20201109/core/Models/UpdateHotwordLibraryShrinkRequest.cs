// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateHotwordLibraryShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The description of the hotword library. Maximum length: 200 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Store the thesaurus of celebrities</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the hotword library.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><em>a0052ff71efbfd4e7e6c66</em></para>
        /// </summary>
        [NameInMap("HotwordLibraryId")]
        [Validation(Required=false)]
        public string HotwordLibraryId { get; set; }

        /// <summary>
        /// <para>The list of hotwords. Maximum length: 300 items.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hotword library for celebrities</para>
        /// </summary>
        [NameInMap("Hotwords")]
        [Validation(Required=false)]
        public string HotwordsShrink { get; set; }

        /// <summary>
        /// <para>The name of the hotword library. Maximum length: 100 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_hotwords</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
